SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--exec [ScheduleJob_GetDueJobs] '2022-09-09', 20, 0

--2017-01-19 JMM - new proc to return available schedule jobs in the mynextep db
--2018-11-11 DPS - Add column for CustomXML
--2019-03-11 DPS - Changed logic to not pull orphaned jobs for AutoFunding
--2022-02-10 NL - Add clause to exclude archived companies
--2022-12-12 NL - Add logic to use end date for scheduled reports
--2023-01-03 NL - Add logic to ensure the end date itself is included. 
ALTER     PROCEDURE [dbo].[ScheduleJob_GetDueJobs]
	@DateTime datetime,
	@JobType int,
	@OrphanedOnly bit = null
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	IF (@JobType = 0) --reports
	BEGIN
		--report schedule job type
		SELECT 
			--schedulejob table data
			sj.ScheduleJobId, sj.ScheduleId, JobType, IsEnabled, NotificationEmail,
			--schedule table data
			s.Frequency,SubFrequency,s.StartDate,HourToRun,[DayOfMonth],FrequencyWeekDay,s.EndDate,s.TimeZoneId,
			--reportschedule specific data
			rs.ReportScheduleId,rs.UserId,u.UserName,rs.Name,rs.ReportName
			,rs.Frequency,rs.Emails,rs.[Format],rs.Settings
			,rs.CompanyId,rs.DeliveryMethod,rs.FtpAddress
			,rs.FtpUsername,rs.FtpPassword,rs.IsSecureFtp
			,sjr.ScheduleJobResultId
		FROM ScheduleJob sj  
		JOIN Schedule s on s.ScheduleID = sj.ScheduleId
		JOIn ReportSchedule rs on rs.ScheduleJobId = sj.ScheduleJobId
		JOIN Users u on u.UserId = rs.UserId
		JOIN Company c on c.companyid = sj.companyid
		LEFT JOIN ScheduleJobResult sjr on sjr.ScheduleJobId = sj.ScheduleJobId 
												AND sjr.Result = -1 ---1 is 'not run' result
												AND @OrphanedOnly = 1
		WHERE u.IsApproved = 1  and c.isapproved =1 
		and s.StartDate <= @DateTime
		--Schedule.EndDate is stored with 00:00:00 time. Adding this logic to ensure records that are the same end date as the current date are returned.
		AND ISNULL(s.EndDate, @DateTime) + 1 >= @DateTime
		AND sj.JobType = @JobType
		AND (@OrphanedOnly = 0 OR (@OrphanedOnly = 1 AND sjr.ScheduleJobResultId IS NOT NULL))
		AND IsEnabled = 1
		AND c.IsArchived = 0

	END

	ELSE IF (@JobType = 1) -- guest account import
	BEGIN
			SELECT	
			--schedulejob table data
			sj.ScheduleJobId, sj.ScheduleId, JobType, IsEnabled, NotificationEmail,
			--schedule table data
			s.Frequency,SubFrequency,s.StartDate,HourToRun,[DayOfMonth],FrequencyWeekDay,s.EndDate,s.TimeZoneId
			,null as ScheduleJobResultId,
			sj.CompanyId
		FROM ScheduleJob sj
		JOIN Schedule s on s.ScheduleID = sj.ScheduleId
		
		WHERE s.StartDate <= @DateTime
		AND sj.JobType = @JobType
		AND IsEnabled = 1
		AND @OrphanedOnly = 0 
	END

	ELSE IF (@JobType = 3) --auto funding
	BEGIN
			SELECT	
			--schedulejob table data
			sj.ScheduleJobId, sj.ScheduleId, JobType, IsEnabled, NotificationEmail,
			--schedule table data
			s.Frequency,SubFrequency,s.StartDate,HourToRun,[DayOfMonth],FrequencyWeekDay,s.EndDate,s.TimeZoneId
			,null as ScheduleJobResultId,
			sj.CompanyId
		FROM ScheduleJob sj
		JOIN Schedule s on s.ScheduleID = sj.ScheduleId
		
		WHERE s.StartDate <= @DateTime
		AND sj.JobType = @JobType
		AND @OrphanedOnly = 0 
		AND IsEnabled = 1
	END

	ELSE IF(@JobType = 5)
	BEGIN
				SELECT	
			--schedulejob table data
			sj.ScheduleJobId, sj.ScheduleId, JobType, IsEnabled, NotificationEmail,
			--schedule table data
			s.Frequency,SubFrequency,s.StartDate,HourToRun,[DayOfMonth],FrequencyWeekDay,s.EndDate,s.TimeZoneId
			,sjr.ScheduleJobResultId,
			sj.CompanyId,
			sj.CustomXML
		FROM ScheduleJob sj
		JOIN Schedule s on s.ScheduleID = sj.ScheduleId
		LEFT JOIN ScheduleJobResult sjr on sjr.ScheduleJobId = sj.ScheduleJobId 
												AND sjr.Result = -1 ---1 is 'not run' result
												AND @OrphanedOnly = 1
		
		WHERE s.StartDate <= @DateTime
		AND sj.JobType = @JobType
		AND (@OrphanedOnly = 0 OR (@OrphanedOnly = 1 AND sjr.ScheduleJobResultId IS NOT NULL))
		AND IsEnabled = 1

	END
	ELSE IF(@JobType = 6) -- software updates job
		BEGIN
			SELECT	
				--schedulejob table data
				sj.ScheduleJobId, sj.ScheduleId, JobType, IsEnabled, NotificationEmail,
				--schedule table data
				s.Frequency,SubFrequency,s.StartDate,HourToRun,[DayOfMonth],FrequencyWeekDay,s.EndDate,s.TimeZoneId
				,null as ScheduleJobResultId,
				sj.CompanyId,			
				sj.ReferenceId,
				sj.CustomXML
			FROM ScheduleJob sj
			JOIN Schedule s on s.ScheduleID = sj.ScheduleId		
			WHERE s.StartDate <= @DateTime and s.EndDate > @DateTime
				and sj.IsEnabled = 1
				AND sj.JobType = @JobType
				AND (@OrphanedOnly = 0)
		END

	--ELSE  IF(@JobType = 7) -- media publishes
	--BEGIN
		
	--	SELECT	
	--		--schedulejob table data
	--		sj.ScheduleJobId, sj.ScheduleId, JobType, IsEnabled, NotificationEmail,
	--		--schedule table data
	--		s.Frequency,SubFrequency,s.StartDate,HourToRun,[DayOfMonth],FrequencyWeekDay,s.EndDate,s.TimeZoneId
	--		,sjr.ScheduleJobResultId,
	--		sj.CompanyId,			
	--			sj.ReferenceId,
	--			sj.CustomXML
	--	FROM ScheduleJob sj
	--	JOIN Schedule s on s.ScheduleID = sj.ScheduleId
	--	LEFT JOIN ScheduleJobResult sjr on sjr.ScheduleJobId = sj.ScheduleJobId 
											
	--	WHERE s.StartDate <= @DateTime
	--	AND sj.JobType = @JobType
	--	AND sjr.ScheduleJobResultId IS NULL --for media only try once. if it failed don't try it again. 
	--	AND IsEnabled = 1
	--END
	ELSE IF (@JobType = 20) -- menu sync
		BEGIN
			SELECT	
				--schedulejob table data
				sj.ScheduleJobId, sj.ScheduleId, JobType, IsEnabled, NotificationEmail,
				--schedule table data
				s.Frequency,SubFrequency,s.StartDate,HourToRun,[DayOfMonth],FrequencyWeekDay,s.EndDate,s.TimeZoneId
				, null as ScheduleJobResultId,
				sj.CompanyId,			
				sj.ReferenceId,
				sj.CustomXML		
			FROM ScheduleJob sj
			JOIN Schedule s on s.ScheduleID = sj.ScheduleId	
			WHERE s.StartDate <= @DateTime 
				AND sj.JobType = @JobType
				AND IsEnabled = 1
		END
	ELSE
	BEGIN
		
		SELECT	
			--schedulejob table data
			sj.ScheduleJobId, sj.ScheduleId, JobType, IsEnabled, NotificationEmail,
			--schedule table data
			s.Frequency,SubFrequency,s.StartDate,HourToRun,[DayOfMonth],FrequencyWeekDay,s.EndDate,s.TimeZoneId
			,sjr.ScheduleJobResultId,
			sj.CompanyId,			
				sj.ReferenceId,
				sj.CustomXML
		FROM ScheduleJob sj
		JOIN Schedule s on s.ScheduleID = sj.ScheduleId
		LEFT JOIN ScheduleJobResult sjr on sjr.ScheduleJobId = sj.ScheduleJobId 
												AND sjr.Result = -1 ---1 is 'not run' result
												AND @OrphanedOnly = 1
		
		WHERE s.StartDate <= @DateTime
		AND sj.JobType = @JobType
		AND (@OrphanedOnly = 0 OR (@OrphanedOnly = 1 AND sjr.ScheduleJobResultId IS NOT NULL))
		AND IsEnabled = 1
	END
END
GO