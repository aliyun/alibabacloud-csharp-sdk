// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Smc20190601.Models
{
    public class DescribeReplicationJobsResponseBody : TeaModel {
        /// <summary>
        /// <para>The page number of the migration task list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        [NameInMap("ReplicationJobs")]
        [Validation(Required=false)]
        public DescribeReplicationJobsResponseBodyReplicationJobs ReplicationJobs { get; set; }
        public class DescribeReplicationJobsResponseBodyReplicationJobs : TeaModel {
            [NameInMap("ReplicationJob")]
            [Validation(Required=false)]
            public List<DescribeReplicationJobsResponseBodyReplicationJobsReplicationJob> ReplicationJob { get; set; }
            public class DescribeReplicationJobsResponseBodyReplicationJobsReplicationJob : TeaModel {
                [NameInMap("BusinessStatus")]
                [Validation(Required=false)]
                public string BusinessStatus { get; set; }

                [NameInMap("ContainerNamespace")]
                [Validation(Required=false)]
                public string ContainerNamespace { get; set; }

                [NameInMap("ContainerRepository")]
                [Validation(Required=false)]
                public string ContainerRepository { get; set; }

                [NameInMap("ContainerTag")]
                [Validation(Required=false)]
                public string ContainerTag { get; set; }

                [NameInMap("CreationTime")]
                [Validation(Required=false)]
                public string CreationTime { get; set; }

                [NameInMap("DataDisks")]
                [Validation(Required=false)]
                public DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobDataDisks DataDisks { get; set; }
                public class DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobDataDisks : TeaModel {
                    [NameInMap("DataDisk")]
                    [Validation(Required=false)]
                    public List<DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobDataDisksDataDisk> DataDisk { get; set; }
                    public class DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobDataDisksDataDisk : TeaModel {
                        [NameInMap("Index")]
                        [Validation(Required=false)]
                        public int? Index { get; set; }

                        [NameInMap("Parts")]
                        [Validation(Required=false)]
                        public DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobDataDisksDataDiskParts Parts { get; set; }
                        public class DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobDataDisksDataDiskParts : TeaModel {
                            [NameInMap("Part")]
                            [Validation(Required=false)]
                            public List<DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobDataDisksDataDiskPartsPart> Part { get; set; }
                            public class DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobDataDisksDataDiskPartsPart : TeaModel {
                                [NameInMap("Block")]
                                [Validation(Required=false)]
                                public bool? Block { get; set; }

                                [NameInMap("Device")]
                                [Validation(Required=false)]
                                public string Device { get; set; }

                                [NameInMap("SizeBytes")]
                                [Validation(Required=false)]
                                public long? SizeBytes { get; set; }

                            }

                        }

                        [NameInMap("Size")]
                        [Validation(Required=false)]
                        public int? Size { get; set; }

                    }

                }

                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                [NameInMap("Disks")]
                [Validation(Required=false)]
                public DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobDisks Disks { get; set; }
                public class DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobDisks : TeaModel {
                    [NameInMap("Data")]
                    [Validation(Required=false)]
                    public DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobDisksData Data { get; set; }
                    public class DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobDisksData : TeaModel {
                        [NameInMap("Data")]
                        [Validation(Required=false)]
                        public List<DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobDisksDataData> Data { get; set; }
                        public class DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobDisksDataData : TeaModel {
                            [NameInMap("DiskId")]
                            [Validation(Required=false)]
                            public string DiskId { get; set; }

                            [NameInMap("LVM")]
                            [Validation(Required=false)]
                            public bool? LVM { get; set; }

                            [NameInMap("Parts")]
                            [Validation(Required=false)]
                            public DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobDisksDataDataParts Parts { get; set; }
                            public class DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobDisksDataDataParts : TeaModel {
                                [NameInMap("Part")]
                                [Validation(Required=false)]
                                public List<DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobDisksDataDataPartsPart> Part { get; set; }
                                public class DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobDisksDataDataPartsPart : TeaModel {
                                    [NameInMap("Block")]
                                    [Validation(Required=false)]
                                    public bool? Block { get; set; }

                                    [NameInMap("Path")]
                                    [Validation(Required=false)]
                                    public string Path { get; set; }

                                    [NameInMap("SizeBytes")]
                                    [Validation(Required=false)]
                                    public long? SizeBytes { get; set; }

                                }

                            }

                            [NameInMap("Size")]
                            [Validation(Required=false)]
                            public int? Size { get; set; }

                        }

                    }

                    [NameInMap("System")]
                    [Validation(Required=false)]
                    public DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobDisksSystem System { get; set; }
                    public class DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobDisksSystem : TeaModel {
                        [NameInMap("DiskId")]
                        [Validation(Required=false)]
                        public string DiskId { get; set; }

                        [NameInMap("LVM")]
                        [Validation(Required=false)]
                        public bool? LVM { get; set; }

                        [NameInMap("Parts")]
                        [Validation(Required=false)]
                        public DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobDisksSystemParts Parts { get; set; }
                        public class DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobDisksSystemParts : TeaModel {
                            [NameInMap("Part")]
                            [Validation(Required=false)]
                            public List<DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobDisksSystemPartsPart> Part { get; set; }
                            public class DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobDisksSystemPartsPart : TeaModel {
                                [NameInMap("Block")]
                                [Validation(Required=false)]
                                public bool? Block { get; set; }

                                [NameInMap("Path")]
                                [Validation(Required=false)]
                                public string Path { get; set; }

                                [NameInMap("SizeBytes")]
                                [Validation(Required=false)]
                                public long? SizeBytes { get; set; }

                            }

                        }

                        [NameInMap("Size")]
                        [Validation(Required=false)]
                        public int? Size { get; set; }

                    }

                }

                [NameInMap("EndTime")]
                [Validation(Required=false)]
                public string EndTime { get; set; }

                [NameInMap("ErrorCode")]
                [Validation(Required=false)]
                public string ErrorCode { get; set; }

                [NameInMap("Frequency")]
                [Validation(Required=false)]
                public int? Frequency { get; set; }

                [NameInMap("ImageId")]
                [Validation(Required=false)]
                public string ImageId { get; set; }

                [NameInMap("ImageName")]
                [Validation(Required=false)]
                public string ImageName { get; set; }

                [NameInMap("InstanceId")]
                [Validation(Required=false)]
                public string InstanceId { get; set; }

                [NameInMap("InstanceRamRole")]
                [Validation(Required=false)]
                public string InstanceRamRole { get; set; }

                [NameInMap("InstanceType")]
                [Validation(Required=false)]
                public string InstanceType { get; set; }

                [NameInMap("JobId")]
                [Validation(Required=false)]
                public string JobId { get; set; }

                [NameInMap("JobType")]
                [Validation(Required=false)]
                public int? JobType { get; set; }

                [NameInMap("LaunchCheckInstances")]
                [Validation(Required=false)]
                public DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobLaunchCheckInstances LaunchCheckInstances { get; set; }
                public class DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobLaunchCheckInstances : TeaModel {
                    [NameInMap("LaunchCheckInstance")]
                    [Validation(Required=false)]
                    public List<DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobLaunchCheckInstancesLaunchCheckInstance> LaunchCheckInstance { get; set; }
                    public class DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobLaunchCheckInstancesLaunchCheckInstance : TeaModel {
                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>i-xxxxxx14hsjdf</para>
                        /// </summary>
                        [NameInMap("CheckInstanceId")]
                        [Validation(Required=false)]
                        public string CheckInstanceId { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>Running</para>
                        /// </summary>
                        [NameInMap("CheckStatus")]
                        [Validation(Required=false)]
                        public string CheckStatus { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>2026-09-01T00:00:01Z</para>
                        /// </summary>
                        [NameInMap("CheckTime")]
                        [Validation(Required=false)]
                        public string CheckTime { get; set; }

                        /// <summary>
                        /// <b>Example:</b>
                        /// <para>{&quot;error_code&quot;:&quot;InternalError&quot;}</para>
                        /// </summary>
                        [NameInMap("ErrorInfo")]
                        [Validation(Required=false)]
                        public string ErrorInfo { get; set; }

                    }

                }

                [NameInMap("LaunchTemplateId")]
                [Validation(Required=false)]
                public string LaunchTemplateId { get; set; }

                [NameInMap("LaunchTemplateVersion")]
                [Validation(Required=false)]
                public string LaunchTemplateVersion { get; set; }

                [NameInMap("LicenseType")]
                [Validation(Required=false)]
                public string LicenseType { get; set; }

                [NameInMap("MaxNumberOfImageToKeep")]
                [Validation(Required=false)]
                public int? MaxNumberOfImageToKeep { get; set; }

                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                [NameInMap("NetMode")]
                [Validation(Required=false)]
                public int? NetMode { get; set; }

                [NameInMap("Progress")]
                [Validation(Required=false)]
                public float? Progress { get; set; }

                [NameInMap("RegionId")]
                [Validation(Required=false)]
                public string RegionId { get; set; }

                [NameInMap("ReplicationJobRuns")]
                [Validation(Required=false)]
                public DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobReplicationJobRuns ReplicationJobRuns { get; set; }
                public class DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobReplicationJobRuns : TeaModel {
                    [NameInMap("ReplicationJobRun")]
                    [Validation(Required=false)]
                    public List<DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobReplicationJobRunsReplicationJobRun> ReplicationJobRun { get; set; }
                    public class DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobReplicationJobRunsReplicationJobRun : TeaModel {
                        [NameInMap("EndTime")]
                        [Validation(Required=false)]
                        public string EndTime { get; set; }

                        [NameInMap("ImageId")]
                        [Validation(Required=false)]
                        public string ImageId { get; set; }

                        [NameInMap("StartTime")]
                        [Validation(Required=false)]
                        public string StartTime { get; set; }

                        [NameInMap("Type")]
                        [Validation(Required=false)]
                        public string Type { get; set; }

                    }

                }

                [NameInMap("ReplicationParameters")]
                [Validation(Required=false)]
                public string ReplicationParameters { get; set; }

                [NameInMap("ResourceGroupId")]
                [Validation(Required=false)]
                public string ResourceGroupId { get; set; }

                [NameInMap("RunOnce")]
                [Validation(Required=false)]
                public bool? RunOnce { get; set; }

                [NameInMap("ScheduledStartTime")]
                [Validation(Required=false)]
                public string ScheduledStartTime { get; set; }

                [NameInMap("SourceId")]
                [Validation(Required=false)]
                public string SourceId { get; set; }

                [NameInMap("StartTime")]
                [Validation(Required=false)]
                public string StartTime { get; set; }

                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                [NameInMap("StatusInfo")]
                [Validation(Required=false)]
                public string StatusInfo { get; set; }

                [NameInMap("SystemDiskParts")]
                [Validation(Required=false)]
                public DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobSystemDiskParts SystemDiskParts { get; set; }
                public class DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobSystemDiskParts : TeaModel {
                    [NameInMap("SystemDiskPart")]
                    [Validation(Required=false)]
                    public List<DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobSystemDiskPartsSystemDiskPart> SystemDiskPart { get; set; }
                    public class DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobSystemDiskPartsSystemDiskPart : TeaModel {
                        [NameInMap("Block")]
                        [Validation(Required=false)]
                        public bool? Block { get; set; }

                        [NameInMap("Device")]
                        [Validation(Required=false)]
                        public string Device { get; set; }

                        [NameInMap("SizeBytes")]
                        [Validation(Required=false)]
                        public long? SizeBytes { get; set; }

                    }

                }

                [NameInMap("SystemDiskSize")]
                [Validation(Required=false)]
                public int? SystemDiskSize { get; set; }

                [NameInMap("Tags")]
                [Validation(Required=false)]
                public DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobTags Tags { get; set; }
                public class DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobTags : TeaModel {
                    [NameInMap("Tag")]
                    [Validation(Required=false)]
                    public List<DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobTagsTag> Tag { get; set; }
                    public class DescribeReplicationJobsResponseBodyReplicationJobsReplicationJobTagsTag : TeaModel {
                        [NameInMap("Key")]
                        [Validation(Required=false)]
                        public string Key { get; set; }

                        [NameInMap("Value")]
                        [Validation(Required=false)]
                        public string Value { get; set; }

                    }

                }

                [NameInMap("TargetType")]
                [Validation(Required=false)]
                public string TargetType { get; set; }

                [NameInMap("TransitionInstanceId")]
                [Validation(Required=false)]
                public string TransitionInstanceId { get; set; }

                [NameInMap("VSwitchId")]
                [Validation(Required=false)]
                public string VSwitchId { get; set; }

                [NameInMap("ValidTime")]
                [Validation(Required=false)]
                public string ValidTime { get; set; }

                [NameInMap("VpcId")]
                [Validation(Required=false)]
                public string VpcId { get; set; }

                [NameInMap("WorkgroupId")]
                [Validation(Required=false)]
                public string WorkgroupId { get; set; }

            }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6E1187E8-843A-4850-B97E-2F17F00D48F7</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of migration jobs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
