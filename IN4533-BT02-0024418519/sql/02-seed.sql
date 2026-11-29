-- sql/02-seed.sql
INSERT INTO members (full_name, email) VALUES
 ('Nguyễn Anh Vân',  'van@example.com'),
 ('Trần Kim Bình',  'binh@example.com'),
 ('Lê Minh Châu',    'chau@example.com'),
 ('Phạm Quốc Dũng', 'dung@example.com'),
 ('Võ Thanh Minh',    'minh@example.com');      -- Minh: chưa đăng ký khóa nào

INSERT INTO courses (title, capacity) VALUES
 ('Lập trình Back End', 40),
 ('Phát triển phần mềm hướng đối tượng',      50),
 ('Lập trình Front End',  30);                -- khóa 3: chưa có phiếu nào

INSERT INTO registrations (member_id, course_id, status) VALUES
 (1, 1, 'confirmed'),
 (2, 1, 'confirmed'),
 (3, 1, 'pending'),
 (1, 2, 'cancelled'),
 (2, 2, 'pending'),
 (4, 2, 'confirmed');