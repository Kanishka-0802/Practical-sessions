create database EmployeeDB



create table tower (TowerID int primary key ,TowerName varchar(50) not null)

create table grade (GradeID int primary key , GradeName varchar(10) not null)

create table salary (SalaryID int  primary key ,GradeID int foreign key references grade(GradeID) ,BasicSalary decimal(10,2),HRA decimal(10,2),Allowance decimal(10,2))

create table employee (EmployeeID int primary key,EmployeeName varchar(100),TowerID int foreign key references tower(TowerID)  ,GradeID int foreign key references grade(GradeID) ,DateOfJoining date ,IsActive  bit)

--------------------------------------------------------------------
create procedure sp_InsertEmployee
@emp_id int ,@emp_name varchar(100),@tid int,@gid int ,@doj date ,@active bit
as
begin 
insert into employee  (EmployeeID, EmployeeName, TowerID, GradeID, DateOfJoining, IsActive) values(@emp_id ,@emp_name,@tid,@gid ,@doj ,@active)
end

exec sp_InsertEmployee @emp_id =1010,@emp_name='kanishka',@tid=1,@gid=2,@doj='2024-12-03' ,@active=1

---------------------------------------------------------------------
insert into tower values(3,'Adminstrator'),(4,'Backoffice'),(5,'Claims')
insert into grade values(3,'C'),(4,'D'),(5,'O')

select * from employee
select * from tower
select * from grade
select * from salary

---------------------------------------------------------------------
create  procedure sp_UpdateEmployeeDetails
@emp_id int,@tid int,@gid int
as
begin
update employee set TowerID =@tid , GradeID = @gid where EmployeeID=@emp_id
end 
---------------------------------------------------------------------
create procedure sp_GetEmployeeDetails
as
begin 
select e.employeename, t.towername, g.gradename, s.basicsalary, s.hra, s.allowance, (s.basicsalary + s.hra + s.allowance) as totalsalary from employee 
e inner join tower t on e.towerid = t.towerid inner join grade g on 
e.gradeid = g.gradeid inner join salary s on g.gradeid = s.gradeid where e.isactive = 1
end

exec sp_GetEmployeeDetails


---------------------------------------------------------------------
create procedure sp_DeactivateEmployee
@emp_id int
as
begin
update employee set IsActive=0 where EmployeeID=@emp_id
end

---------------------------------------------------------------------
insert into Salary values (4, 4, 55000, 26000, 12000), (5, 5, 34000, 19000, 13000)
