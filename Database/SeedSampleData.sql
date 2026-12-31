-- Script tùy chọn: thêm dữ liệu mẫu cho bảng CandidateSkill và Job
-- An toàn khi chạy nhiều lần (idempotent), tự tra cứu CVNo qua EmailAddress và SkillNo qua SkillName.
USE [Candidates];
GO

-- Helper inline inserts for CandidateSkill
INSERT INTO dbo.CandidateSkill (CVNo, SkillNo)
SELECT c.CVNo, s.SkillNo
FROM (VALUES
    (N'a@gmail.com', N'C#'),
    (N'a@gmail.com', N'Spring Boot (Java)'),
    (N'b@gmail.com', N'C#'),
    (N'b@gmail.com', N'Java'),
    (N'c@gmail.com', N'Python'),
    (N'c@gmail.com', N'HTML, CSS, Javascript'),
    (N'd@gmail.com', N'Java'),
    (N'd@gmail.com', N'Spring Boot (Java)'),
    (N'e@gmail.com', N'Java'),
    (N'e@gmail.com', N'Python'),
    (N'e@gmail.com', N'HTML, CSS, Javascript')
) AS v(EmailAddress, SkillName)
INNER JOIN dbo.Candidate c ON c.EmailAddress = v.EmailAddress
INNER JOIN dbo.Skill s ON s.SkillName = v.SkillName
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.CandidateSkill cs
    WHERE cs.CVNo = c.CVNo AND cs.SkillNo = s.SkillNo
);
GO

-- Sample Jobs
INSERT INTO dbo.Job (JobTitle, JobDescription, RequiredSkillId, RequiredExperience, RequiredMaxSalary)
SELECT v.JobTitle, v.JobDescription, s.SkillNo, v.RequiredExperience, v.RequiredMaxSalary
FROM (VALUES
    (N'Senior Full Stack Developer C#', N'Lập trình C#', N'C#', 1, CAST(7000.00 AS decimal(18, 2))),
    (N'Chuyên viên lập trình Java', N'Lập trình Java / Spring Boot', N'Java', 2, CAST(7000.00 AS decimal(18, 2))),
    (N'Chuyên viên lập trình Front-end', N'HTML, CSS, Javascript', N'HTML, CSS, Javascript', 2, CAST(6500.00 AS decimal(18, 2)))
) AS v(JobTitle, JobDescription, SkillName, RequiredExperience, RequiredMaxSalary)
INNER JOIN dbo.Skill s ON s.SkillName = v.SkillName
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.Job j
    WHERE j.JobTitle = v.JobTitle
);
GO
