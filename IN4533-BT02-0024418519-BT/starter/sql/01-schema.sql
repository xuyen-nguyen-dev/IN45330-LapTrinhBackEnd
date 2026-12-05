-- sql/01-schema.sql (starter)
CREATE TABLE members (
  id        INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  full_name VARCHAR(100) NOT NULL,
  email     VARCHAR(150) NOT NULL UNIQUE
);

-- TODO(bt02-1.2): courses (id, title, capacity)
-- TODO(bt02-1.2): registrations (id, member_id FK, course_id FK,
--                 status DEFAULT 'pending' + CHECK 3 values, UNIQUE (member_id, course_id))
