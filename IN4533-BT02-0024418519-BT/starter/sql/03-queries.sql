-- sql/03-queries.sql (starter)

-- (a) TODO(bt02-1.4): full name + course title of every 'confirmed' registration, sorted by name.

-- (b) Number of registrations per course, including courses with none.
SELECT c.title, COUNT(r.id) AS so_dang_ky
FROM courses c
LEFT JOIN registrations r ON r.course_id = c.id
GROUP BY c.id, c.title;   -- TODO(bt02-1.4): explain in one line why LEFT JOIN and not JOIN

-- (c) TODO(bt02-1.4): members who have not registered for any course.
