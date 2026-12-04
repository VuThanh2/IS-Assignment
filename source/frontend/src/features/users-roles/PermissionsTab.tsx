import { useCallback } from 'react';
import { LoadError, Loading } from '../../shared/components/DataStates';
import { humanize } from '../../shared/lib/format';
import { roleLabel, ROLES } from '../../shared/lib/roles';
import { useAsyncData } from '../../shared/lib/use-async-data';
import { getPolicies } from './users-roles.api';
import type { PolicyDefinition } from './users-roles.types';

const MATRIX_REFERENCE = /\s*\((AC-[^)]+)\)\.?$/;

/** Role × permission matrix, read from the same definitions the API enforces. */
export function PermissionsTab() {
  const policies = useAsyncData(useCallback(() => getPolicies(), []));

  if (policies.error) {
    return <LoadError error={policies.error} onRetry={policies.reload} />;
  }
  if (!policies.data) {
    return <Loading />;
  }

  return (
    <section className="card card-flush">
      <div className="table-wrap">
        <table className="table matrix">
          <thead>
            <tr>
              <th scope="col">Permission</th>
              {ROLES.map((role) => (
                <th key={role} scope="col" className="matrix-role">{roleLabel(role)}</th>
              ))}
            </tr>
          </thead>
          <tbody>
            {policies.data.map((policy) => (
              <PolicyRow key={policy.name} policy={policy} />
            ))}
          </tbody>
        </table>
      </div>
      <p className="table-footnote">
        Anything not listed here is denied. Scope notes describe extra limits the server checks on each record.
      </p>
    </section>
  );
}

function PolicyRow({ policy }: { policy: PolicyDefinition }) {
  const match = MATRIX_REFERENCE.exec(policy.description);
  const description = match ? policy.description.slice(0, match.index) : policy.description;

  return (
    <tr>
      <th scope="row" className="matrix-permission">
        <div className="matrix-name">{humanize(policy.name)}</div>
        <div className="matrix-description">{description}{match && <span className="matrix-ref"> {match[1]}</span>}</div>
        {policy.scope && <div className="matrix-scope">{policy.scope}</div>}
      </th>
      {ROLES.map((role) =>
        policy.roles.includes(role) ? (
          <td key={role} className="matrix-cell matrix-allow">
            <svg viewBox="0 0 16 16" aria-hidden="true"><path d="M3.5 8.5l3 3 6-7" /></svg>
            <span className="visually-hidden">Allowed</span>
          </td>
        ) : (
          <td key={role} className="matrix-cell matrix-deny">
            <span aria-hidden="true">–</span>
            <span className="visually-hidden">Not allowed</span>
          </td>
        ),
      )}
    </tr>
  );
}
