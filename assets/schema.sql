IF DB_ID(N'StudentMaintenance') IS NULL
BEGIN
    CREATE DATABASE [StudentMaintenance]
END
GO

USE [StudentMaintenance]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Person](
	[Person ID] [int] IDENTITY(1,1) NOT NULL,
	[Last Name] [nvarchar](100) NOT NULL,
	[Given Name] [nvarchar](100) NOT NULL,
	[Middle Name] [nvarchar](100) NOT NULL,
 CONSTRAINT [PK_Person] PRIMARY KEY CLUSTERED
(
	[Person ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Program](
	[Program ID] [int] IDENTITY(1,1) NOT NULL,
	[Program Description] [nvarchar](200) NOT NULL,
 CONSTRAINT [PK_Program] PRIMARY KEY CLUSTERED
(
	[Program ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Student](
	[Person ID] [int] NOT NULL,
	[Student Number] [nvarchar](10) NOT NULL,
	[Year] [int] NOT NULL,
	[Program ID] [int] NOT NULL,
 CONSTRAINT [PK_Student] PRIMARY KEY CLUSTERED
(
	[Person ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Program] ON
GO
INSERT [dbo].[Program] ([Program ID], [Program Description]) VALUES (1, N'Computer Engineering')
GO
INSERT [dbo].[Program] ([Program ID], [Program Description]) VALUES (2, N'Electrical Engineering')
GO
INSERT [dbo].[Program] ([Program ID], [Program Description]) VALUES (3, N'Electronics Engineering')
GO
INSERT [dbo].[Program] ([Program ID], [Program Description]) VALUES (4, N'Mechanical Engineering')
GO
INSERT [dbo].[Program] ([Program ID], [Program Description]) VALUES (5, N'Chemical Engineering')
GO
INSERT [dbo].[Program] ([Program ID], [Program Description]) VALUES (6, N'Civil Engineering')
GO
INSERT [dbo].[Program] ([Program ID], [Program Description]) VALUES (7, N'Construction Engineering Management')
GO
INSERT [dbo].[Program] ([Program ID], [Program Description]) VALUES (8, N'Manufacturing Engineering')
GO
SET IDENTITY_INSERT [dbo].[Program] OFF
GO
ALTER TABLE [dbo].[Student]  WITH CHECK ADD  CONSTRAINT [FK_Student_Person] FOREIGN KEY([Person ID])
REFERENCES [dbo].[Person] ([Person ID])
GO
ALTER TABLE [dbo].[Student] CHECK CONSTRAINT [FK_Student_Person]
GO
ALTER TABLE [dbo].[Student]  WITH CHECK ADD  CONSTRAINT [FK_Student_Program] FOREIGN KEY([Program ID])
REFERENCES [dbo].[Program] ([Program ID])
GO
ALTER TABLE [dbo].[Student] CHECK CONSTRAINT [FK_Student_Program]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_add_person]
	@lastname nvarchar(100),
	@firstname nvarchar(100),
	@middlename nvarchar(100)
AS
BEGIN
	insert into [dbo].[Person] ([Last Name],[Given Name],[Middle Name])
	values (@lastname, @firstname, @middlename)
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_add_program]
@description nvarchar(200)
AS
BEGIN
	insert into [dbo].[Program] ([Program Description])
	values (@description)
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_add_student]
@personid int,
@studentnumber nvarchar(10),
@programid int,
@year int,
@result int OUT
AS
BEGIN

	if not exists (select 1 from [dbo].[Person] where [Person ID] = @personid)
	begin
		set @result = 10;
		return;
	end;

	if not exists (select 1 from [dbo].[Program] where [Program ID] = @programid)
	begin
		set @result = 20;
		return;
	end;

	if exists (select 1 from [dbo].[Student] where [Person ID] = @personid)
	begin
		set @result = 30;
		return;
	end;

	insert into [dbo].[Student] ([Year], [Student Number], [Person ID], [Program ID])
	values (@year, @studentnumber, @personid, @programid)

	set @result = @@ROWCOUNT;
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_delete_person]
@id int
AS
BEGIN
	delete from [dbo].[Person]
	where [Person ID] = @id

	return @@ROWCOUNT
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_delete_program]
	@id int
AS
BEGIN
	delete from [dbo].[Program]
	where [Program ID] = @id

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_delete_student]
@id int
AS
BEGIN
	delete from [dbo].[Student]
	where [Person ID] = @id
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_delete_student_detailed]
AS
BEGIN
	delete from [dbo].[Student];
	delete from [dbo].[Person];
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_edit_person]
@id int,
@lastname nvarchar(100),
@givenname nvarchar(100),
@middlename nvarchar(100)
AS
BEGIN
	update [dbo].[Person] set
	[Last Name] = @lastname,
	[Given Name] = @givenname,
	[Middle Name] = @middlename
	where [Person ID] = @id

	return @@ROWCOUNT
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_edit_program]
	@id int,
	@description nvarchar(200)
AS
BEGIN
	update [dbo].[Program] set
	[Program Description] = @description
	where [Program ID] = @id
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_edit_student]
@personid int,
@studentnumber nvarchar(10),
@programid int,
@year int,
@result int OUT
AS
BEGIN

	if not exists (select 1 from [dbo].[Program] where [Program ID] = @programid)
	begin
		set @result = 20;
		return;
	end;

	update [dbo].[Student] set
	[Program ID] = @programid,
	[Student Number] = @studentnumber,
	[Year] = @year
	where [Person ID] = @personid

	set @result = @@ROWCOUNT
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_view_person]
@id int
AS
BEGIN
	SET NOCOUNT ON;

	select [Person ID], [Last Name], [Given Name], [Middle Name] from [dbo].[Person]
	where [Person ID] = @id
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_view_program]
	@id int
AS
BEGIN
	set nocount on;

	select [Program ID], [Program Description] from [dbo].[Program]
	where [Program ID] = @id
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_view_programs]
AS
BEGIN
	SET NOCOUNT ON;

	select [Program ID], [Program Description] from [dbo].[Program]
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_view_student]
@id int
	AS
BEGIN
	SET NOCOUNT ON;
	select [Person ID], [Student Number], [Program ID], [Year] from [dbo].[Student]
	where [Person ID] = @id
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_view_student_detailed]
@personid int = NULL,
@studentnumber nvarchar(10) = NULL
AS
BEGIN
	SET NOCOUNT ON;

	select [A].[Person ID], [A].[Last Name], [A].[Given Name], [A].[Middle Name], [B].[Student Number], [C].[Program Description], [B].[Year] from [dbo].[Person] as [A]
	left join [dbo].[Student] as [B]
	on [A].[Person ID] = [B].[Person ID]
	left join [dbo].[Program] as [C]
	on [B].[Program ID] = [C].[Program ID]
	where (@personid is null or [B].[Person ID] = @personid) and (@studentnumber is null or [B].[Student Number] = @studentnumber)
END
GO
