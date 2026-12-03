// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Smc20190601.Models
{
    public class DescribeSourceServersResponseBody : TeaModel {
        /// <summary>
        /// <para>The page number of the migration source list.</para>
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

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>410E6073-66D0-45D3-AB3E-4DC3F5E4****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        [NameInMap("SourceServers")]
        [Validation(Required=false)]
        public DescribeSourceServersResponseBodySourceServers SourceServers { get; set; }
        public class DescribeSourceServersResponseBodySourceServers : TeaModel {
            [NameInMap("SourceServer")]
            [Validation(Required=false)]
            public List<DescribeSourceServersResponseBodySourceServersSourceServer> SourceServer { get; set; }
            public class DescribeSourceServersResponseBodySourceServersSourceServer : TeaModel {
                [NameInMap("AgentVersion")]
                [Validation(Required=false)]
                public string AgentVersion { get; set; }

                [NameInMap("Architecture")]
                [Validation(Required=false)]
                public string Architecture { get; set; }

                [NameInMap("CreationTime")]
                [Validation(Required=false)]
                public string CreationTime { get; set; }

                [NameInMap("DataDisks")]
                [Validation(Required=false)]
                public DescribeSourceServersResponseBodySourceServersSourceServerDataDisks DataDisks { get; set; }
                public class DescribeSourceServersResponseBodySourceServersSourceServerDataDisks : TeaModel {
                    [NameInMap("DataDisk")]
                    [Validation(Required=false)]
                    public List<DescribeSourceServersResponseBodySourceServersSourceServerDataDisksDataDisk> DataDisk { get; set; }
                    public class DescribeSourceServersResponseBodySourceServersSourceServerDataDisksDataDisk : TeaModel {
                        [NameInMap("Index")]
                        [Validation(Required=false)]
                        public int? Index { get; set; }

                        [NameInMap("Parts")]
                        [Validation(Required=false)]
                        public DescribeSourceServersResponseBodySourceServersSourceServerDataDisksDataDiskParts Parts { get; set; }
                        public class DescribeSourceServersResponseBodySourceServersSourceServerDataDisksDataDiskParts : TeaModel {
                            [NameInMap("Part")]
                            [Validation(Required=false)]
                            public List<DescribeSourceServersResponseBodySourceServersSourceServerDataDisksDataDiskPartsPart> Part { get; set; }
                            public class DescribeSourceServersResponseBodySourceServersSourceServerDataDisksDataDiskPartsPart : TeaModel {
                                [NameInMap("CanBlock")]
                                [Validation(Required=false)]
                                public bool? CanBlock { get; set; }

                                [NameInMap("Device")]
                                [Validation(Required=false)]
                                public string Device { get; set; }

                                [NameInMap("Need")]
                                [Validation(Required=false)]
                                public bool? Need { get; set; }

                                [NameInMap("Path")]
                                [Validation(Required=false)]
                                public string Path { get; set; }

                                [NameInMap("SizeBytes")]
                                [Validation(Required=false)]
                                public long? SizeBytes { get; set; }

                            }

                        }

                        [NameInMap("Path")]
                        [Validation(Required=false)]
                        public string Path { get; set; }

                        [NameInMap("Size")]
                        [Validation(Required=false)]
                        public int? Size { get; set; }

                    }

                }

                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <b>if can be null:</b>
                /// <c>false</c>
                /// </summary>
                [NameInMap("Disks")]
                [Validation(Required=false)]
                public DescribeSourceServersResponseBodySourceServersSourceServerDisks Disks { get; set; }
                public class DescribeSourceServersResponseBodySourceServersSourceServerDisks : TeaModel {
                    [NameInMap("Data")]
                    [Validation(Required=false)]
                    public DescribeSourceServersResponseBodySourceServersSourceServerDisksData Data { get; set; }
                    public class DescribeSourceServersResponseBodySourceServersSourceServerDisksData : TeaModel {
                        [NameInMap("Data")]
                        [Validation(Required=false)]
                        public List<DescribeSourceServersResponseBodySourceServersSourceServerDisksDataData> Data { get; set; }
                        public class DescribeSourceServersResponseBodySourceServersSourceServerDisksDataData : TeaModel {
                            [NameInMap("Offset")]
                            [Validation(Required=false)]
                            public long? Offset { get; set; }

                            [NameInMap("Parts")]
                            [Validation(Required=false)]
                            public DescribeSourceServersResponseBodySourceServersSourceServerDisksDataDataParts Parts { get; set; }
                            public class DescribeSourceServersResponseBodySourceServersSourceServerDisksDataDataParts : TeaModel {
                                [NameInMap("Part")]
                                [Validation(Required=false)]
                                public List<DescribeSourceServersResponseBodySourceServersSourceServerDisksDataDataPartsPart> Part { get; set; }
                                public class DescribeSourceServersResponseBodySourceServersSourceServerDisksDataDataPartsPart : TeaModel {
                                    [NameInMap("CanBlock")]
                                    [Validation(Required=false)]
                                    public bool? CanBlock { get; set; }

                                    [NameInMap("Path")]
                                    [Validation(Required=false)]
                                    public string Path { get; set; }

                                    [NameInMap("SizeBytes")]
                                    [Validation(Required=false)]
                                    public long? SizeBytes { get; set; }

                                    [NameInMap("Type")]
                                    [Validation(Required=false)]
                                    public string Type { get; set; }

                                }

                            }

                            [NameInMap("Size")]
                            [Validation(Required=false)]
                            public int? Size { get; set; }

                        }

                    }

                    /// <summary>
                    /// <b>if can be null:</b>
                    /// <c>false</c>
                    /// </summary>
                    [NameInMap("System")]
                    [Validation(Required=false)]
                    public DescribeSourceServersResponseBodySourceServersSourceServerDisksSystem System { get; set; }
                    public class DescribeSourceServersResponseBodySourceServersSourceServerDisksSystem : TeaModel {
                        [NameInMap("Offset")]
                        [Validation(Required=false)]
                        public long? Offset { get; set; }

                        [NameInMap("Parts")]
                        [Validation(Required=false)]
                        public DescribeSourceServersResponseBodySourceServersSourceServerDisksSystemParts Parts { get; set; }
                        public class DescribeSourceServersResponseBodySourceServersSourceServerDisksSystemParts : TeaModel {
                            [NameInMap("Part")]
                            [Validation(Required=false)]
                            public List<DescribeSourceServersResponseBodySourceServersSourceServerDisksSystemPartsPart> Part { get; set; }
                            public class DescribeSourceServersResponseBodySourceServersSourceServerDisksSystemPartsPart : TeaModel {
                                [NameInMap("CanBlock")]
                                [Validation(Required=false)]
                                public bool? CanBlock { get; set; }

                                [NameInMap("Path")]
                                [Validation(Required=false)]
                                public string Path { get; set; }

                                [NameInMap("SizeBytes")]
                                [Validation(Required=false)]
                                public long? SizeBytes { get; set; }

                                [NameInMap("Type")]
                                [Validation(Required=false)]
                                public string Type { get; set; }

                            }

                        }

                        [NameInMap("Size")]
                        [Validation(Required=false)]
                        public int? Size { get; set; }

                    }

                }

                [NameInMap("ErrorCode")]
                [Validation(Required=false)]
                public string ErrorCode { get; set; }

                [NameInMap("HeartbeatRate")]
                [Validation(Required=false)]
                public int? HeartbeatRate { get; set; }

                [NameInMap("JobId")]
                [Validation(Required=false)]
                public string JobId { get; set; }

                [NameInMap("KernelLevel")]
                [Validation(Required=false)]
                public int? KernelLevel { get; set; }

                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                [NameInMap("Platform")]
                [Validation(Required=false)]
                public string Platform { get; set; }

                [NameInMap("ReplicationDriver")]
                [Validation(Required=false)]
                public string ReplicationDriver { get; set; }

                [NameInMap("ResourceGroupId")]
                [Validation(Required=false)]
                public string ResourceGroupId { get; set; }

                [NameInMap("SourceId")]
                [Validation(Required=false)]
                public string SourceId { get; set; }

                [NameInMap("State")]
                [Validation(Required=false)]
                public string State { get; set; }

                [NameInMap("StatusInfo")]
                [Validation(Required=false)]
                public string StatusInfo { get; set; }

                [NameInMap("SystemDiskParts")]
                [Validation(Required=false)]
                public DescribeSourceServersResponseBodySourceServersSourceServerSystemDiskParts SystemDiskParts { get; set; }
                public class DescribeSourceServersResponseBodySourceServersSourceServerSystemDiskParts : TeaModel {
                    [NameInMap("SystemDiskPart")]
                    [Validation(Required=false)]
                    public List<DescribeSourceServersResponseBodySourceServersSourceServerSystemDiskPartsSystemDiskPart> SystemDiskPart { get; set; }
                    public class DescribeSourceServersResponseBodySourceServersSourceServerSystemDiskPartsSystemDiskPart : TeaModel {
                        [NameInMap("CanBlock")]
                        [Validation(Required=false)]
                        public bool? CanBlock { get; set; }

                        [NameInMap("Device")]
                        [Validation(Required=false)]
                        public string Device { get; set; }

                        [NameInMap("Need")]
                        [Validation(Required=false)]
                        public bool? Need { get; set; }

                        [NameInMap("Path")]
                        [Validation(Required=false)]
                        public string Path { get; set; }

                        [NameInMap("SizeBytes")]
                        [Validation(Required=false)]
                        public long? SizeBytes { get; set; }

                    }

                }

                [NameInMap("SystemDiskSize")]
                [Validation(Required=false)]
                public int? SystemDiskSize { get; set; }

                [NameInMap("SystemInfo")]
                [Validation(Required=false)]
                public string SystemInfo { get; set; }

                [NameInMap("Tags")]
                [Validation(Required=false)]
                public DescribeSourceServersResponseBodySourceServersSourceServerTags Tags { get; set; }
                public class DescribeSourceServersResponseBodySourceServersSourceServerTags : TeaModel {
                    [NameInMap("Tag")]
                    [Validation(Required=false)]
                    public List<DescribeSourceServersResponseBodySourceServersSourceServerTagsTag> Tag { get; set; }
                    public class DescribeSourceServersResponseBodySourceServersSourceServerTagsTag : TeaModel {
                        [NameInMap("Key")]
                        [Validation(Required=false)]
                        public string Key { get; set; }

                        [NameInMap("Value")]
                        [Validation(Required=false)]
                        public string Value { get; set; }

                    }

                }

                [NameInMap("WorkgroupId")]
                [Validation(Required=false)]
                public string WorkgroupId { get; set; }

            }

        }

        /// <summary>
        /// <para>The total number of migration sources.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
