-- Sinh từ EF Core migrations (dotnet ef migrations script), phần GRANT cuối file viết tay.
-- Chạy bằng tài khoản owner, sau create-app-user.sh.

CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    migration_id character varying(150) NOT NULL,
    product_version character varying(32) NOT NULL,
    CONSTRAINT pk___ef_migrations_history PRIMARY KEY (migration_id)
);

START TRANSACTION;
CREATE TABLE audit_logs (
    id bigint GENERATED ALWAYS AS IDENTITY,
    timestamp timestamp with time zone NOT NULL,
    actor_user_id uuid,
    actor_username character varying(64),
    event_type character varying(64) NOT NULL,
    target_type character varying(64) NOT NULL,
    target_id character varying(128),
    result character varying(16) NOT NULL,
    details character varying(500),
    CONSTRAINT pk_audit_logs PRIMARY KEY (id)
);

CREATE TABLE courses (
    id uuid NOT NULL,
    code character varying(16) NOT NULL,
    name character varying(200) NOT NULL,
    CONSTRAINT pk_courses PRIMARY KEY (id)
);

CREATE TABLE users (
    id uuid NOT NULL,
    username character varying(32) NOT NULL,
    password_hash character varying(256) NOT NULL,
    is_active boolean NOT NULL,
    CONSTRAINT pk_users PRIMARY KEY (id)
);

CREATE TABLE course_assignments (
    course_id uuid NOT NULL,
    lecturer_id uuid NOT NULL,
    CONSTRAINT pk_course_assignments PRIMARY KEY (course_id, lecturer_id),
    CONSTRAINT fk_course_assignments_courses_course_id FOREIGN KEY (course_id) REFERENCES courses (id) ON DELETE CASCADE,
    CONSTRAINT fk_course_assignments_users_lecturer_id FOREIGN KEY (lecturer_id) REFERENCES users (id) ON DELETE RESTRICT
);

CREATE TABLE student_profiles (
    id uuid NOT NULL,
    student_code character varying(8) NOT NULL,
    full_name character varying(100) NOT NULL,
    address character varying(200),
    email character varying(254) NOT NULL,
    phone character varying(16),
    CONSTRAINT pk_student_profiles PRIMARY KEY (id),
    CONSTRAINT fk_student_profiles_users_id FOREIGN KEY (id) REFERENCES users (id) ON DELETE RESTRICT
);

CREATE TABLE user_roles (
    user_id uuid NOT NULL,
    role character varying(32) NOT NULL,
    CONSTRAINT pk_user_roles PRIMARY KEY (user_id, role),
    CONSTRAINT fk_user_roles_users_user_id FOREIGN KEY (user_id) REFERENCES users (id) ON DELETE CASCADE
);

CREATE TABLE user_sessions (
    id character varying(64) NOT NULL,
    user_id uuid NOT NULL,
    ticket bytea NOT NULL,
    created_at timestamp with time zone NOT NULL,
    expires_at timestamp with time zone NOT NULL,
    CONSTRAINT pk_user_sessions PRIMARY KEY (id),
    CONSTRAINT fk_user_sessions_users_user_id FOREIGN KEY (user_id) REFERENCES users (id) ON DELETE CASCADE
);

CREATE TABLE enrollments (
    id uuid NOT NULL,
    student_id uuid NOT NULL,
    course_id uuid NOT NULL,
    enrolled_at timestamp with time zone NOT NULL,
    CONSTRAINT pk_enrollments PRIMARY KEY (id),
    CONSTRAINT fk_enrollments_courses_course_id FOREIGN KEY (course_id) REFERENCES courses (id) ON DELETE RESTRICT,
    CONSTRAINT fk_enrollments_student_profiles_student_id FOREIGN KEY (student_id) REFERENCES student_profiles (id) ON DELETE RESTRICT
);

CREATE TABLE grades (
    enrollment_id uuid NOT NULL,
    score numeric(4,2) NOT NULL,
    recorded_by uuid NOT NULL,
    recorded_at timestamp with time zone NOT NULL,
    CONSTRAINT pk_grades PRIMARY KEY (enrollment_id),
    CONSTRAINT ck_grades_score_range CHECK (score >= 0 AND score <= 10),
    CONSTRAINT fk_grades_enrollments_id FOREIGN KEY (enrollment_id) REFERENCES enrollments (id) ON DELETE CASCADE,
    CONSTRAINT fk_grades_users_recorded_by FOREIGN KEY (recorded_by) REFERENCES users (id) ON DELETE RESTRICT
);

CREATE INDEX ix_audit_logs_event_type_timestamp ON audit_logs (event_type, timestamp);

CREATE INDEX ix_audit_logs_timestamp ON audit_logs (timestamp);

CREATE INDEX ix_course_assignments_lecturer_id ON course_assignments (lecturer_id);

CREATE UNIQUE INDEX ix_courses_code ON courses (code);

CREATE INDEX ix_enrollments_course_id ON enrollments (course_id);

CREATE UNIQUE INDEX ix_enrollments_student_id_course_id ON enrollments (student_id, course_id);

CREATE INDEX ix_grades_recorded_by ON grades (recorded_by);

CREATE UNIQUE INDEX ix_student_profiles_student_code ON student_profiles (student_code);

CREATE INDEX ix_user_sessions_expires_at ON user_sessions (expires_at);

CREATE INDEX ix_user_sessions_user_id ON user_sessions (user_id);

CREATE UNIQUE INDEX ix_users_username ON users (username);

INSERT INTO "__EFMigrationsHistory" (migration_id, product_version)
VALUES ('20261203094945_InitialCreate', '10.0.15');

COMMIT;



-- ==================== Quyền tối thiểu cho app_user ====================
-- app_user không có quyền DDL; chỉ được thao tác đúng những gì use case cần.
REVOKE ALL ON ALL TABLES IN SCHEMA public FROM PUBLIC;
GRANT USAGE ON SCHEMA public TO app_user;

GRANT SELECT, INSERT, UPDATE         ON users            TO app_user;
GRANT SELECT, INSERT, DELETE         ON user_roles       TO app_user;
GRANT SELECT, INSERT, UPDATE         ON student_profiles TO app_user;
GRANT SELECT, INSERT, DELETE         ON enrollments      TO app_user;
GRANT SELECT, INSERT, UPDATE, DELETE ON user_sessions    TO app_user;

-- Không có API xóa điểm.
GRANT SELECT, INSERT, UPDATE         ON grades           TO app_user;

-- Course và phân công Lecturer chỉ đến từ seed data.
GRANT SELECT                         ON courses            TO app_user;
GRANT SELECT                         ON course_assignments TO app_user;

-- Append-only: không UPDATE / DELETE, kể cả khi app bị khai thác.
GRANT SELECT, INSERT                 ON audit_logs       TO app_user;
