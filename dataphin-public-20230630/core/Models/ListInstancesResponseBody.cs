// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class ListInstancesResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code. A value of OK indicates that the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The HTTP status code returned by the backend.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The pagination result.</para>
        /// </summary>
        [NameInMap("PageResult")]
        [Validation(Required=false)]
        public ListInstancesResponseBodyPageResult PageResult { get; set; }
        public class ListInstancesResponseBodyPageResult : TeaModel {
            /// <summary>
            /// <para>The paginated records.</para>
            /// </summary>
            [NameInMap("Data")]
            [Validation(Required=false)]
            public List<ListInstancesResponseBodyPageResultData> Data { get; set; }
            public class ListInstancesResponseBodyPageResultData : TeaModel {
                /// <summary>
                /// <para>The number of automatic retries by the system.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("AutoRetryTimes")]
                [Validation(Required=false)]
                public int? AutoRetryTimes { get; set; }

                /// <summary>
                /// <para>The name of the baseline to which the instance belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;基线A&quot;]</para>
                /// </summary>
                [NameInMap("BelongBaselineName")]
                [Validation(Required=false)]
                public List<string> BelongBaselineName { get; set; }

                /// <summary>
                /// <para>The business date. The format is YYYY-MM-DD.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2024-05-30</para>
                /// </summary>
                [NameInMap("BizDate")]
                [Validation(Required=false)]
                public string BizDate { get; set; }

                /// <summary>
                /// <para>The scheduled time. The format is YYYY-MM-DD HH:mm:ss.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2024-05-30 16:47:13</para>
                /// </summary>
                [NameInMap("DueTime")]
                [Validation(Required=false)]
                public string DueTime { get; set; }

                /// <summary>
                /// <para>The execution duration, in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>60s</para>
                /// </summary>
                [NameInMap("Duration")]
                [Validation(Required=false)]
                public string Duration { get; set; }

                /// <summary>
                /// <para>The execution end time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1767323105000</para>
                /// </summary>
                [NameInMap("EndExecuteTime")]
                [Validation(Required=false)]
                public long? EndExecuteTime { get; set; }

                /// <summary>
                /// <para>The node extension information, which includes specific information for instances of different business systems, such as the file ID of a pipeline, whether a logical table is a hierarchy dimension, mid node information, and the instance output name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;originalTaskTag&quot;:&quot;fileId=7879062140670328&quot;,&quot;env&quot;:&quot;prod&quot;,&quot;sop_output_name&quot;:[&quot;yn08zs2l6ak86ie53asam81k82cgm3x3&quot;],&quot;fileId&quot;:&quot;7879062140670328&quot;}</para>
                /// </summary>
                [NameInMap("ExtendInfo")]
                [Validation(Required=false)]
                public string ExtendInfo { get; set; }

                /// <summary>
                /// <para>Indicates whether a related baseline exists.</para>
                /// </summary>
                [NameInMap("HasRelatedBaseline")]
                [Validation(Required=false)]
                public bool? HasRelatedBaseline { get; set; }

                /// <summary>
                /// <para>The instance ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>t_23231</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>Indicates whether the instance is a daily instance in a non-scheduling period.</para>
                /// </summary>
                [NameInMap("InNonSchedulePeriod")]
                [Validation(Required=false)]
                public bool? InNonSchedulePeriod { get; set; }

                /// <summary>
                /// <para>The sequence number of the hourly or minutely instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Index")]
                [Validation(Required=false)]
                public int? Index { get; set; }

                /// <summary>
                /// <para>The node details.</para>
                /// </summary>
                [NameInMap("NodeInfo")]
                [Validation(Required=false)]
                public ListInstancesResponseBodyPageResultDataNodeInfo NodeInfo { get; set; }
                public class ListInstancesResponseBodyPageResultDataNodeInfo : TeaModel {
                    /// <summary>
                    /// <para>The business unit ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>123</para>
                    /// </summary>
                    [NameInMap("BizUnitId")]
                    [Validation(Required=false)]
                    public long? BizUnitId { get; set; }

                    /// <summary>
                    /// <para>The business unit.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>xx test</para>
                    /// </summary>
                    [NameInMap("BizUnitName")]
                    [Validation(Required=false)]
                    public string BizUnitName { get; set; }

                    /// <summary>
                    /// <para>The resource group information.</para>
                    /// </summary>
                    [NameInMap("BriefResourceGroupDto")]
                    [Validation(Required=false)]
                    public ListInstancesResponseBodyPageResultDataNodeInfoBriefResourceGroupDto BriefResourceGroupDto { get; set; }
                    public class ListInstancesResponseBodyPageResultDataNodeInfoBriefResourceGroupDto : TeaModel {
                        /// <summary>
                        /// <para>The resource group ID.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>rg-123456</para>
                        /// </summary>
                        [NameInMap("Id")]
                        [Validation(Required=false)]
                        public string Id { get; set; }

                        /// <summary>
                        /// <para>The resource group name.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Default resource group</para>
                        /// </summary>
                        [NameInMap("Name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                        /// <summary>
                        /// <para>The resource group status.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>NORMAL</para>
                        /// </summary>
                        [NameInMap("Status")]
                        [Validation(Required=false)]
                        public string Status { get; set; }

                    }

                    /// <summary>
                    /// <para>The configured resource group information.</para>
                    /// </summary>
                    [NameInMap("ConfigBriefResourceGroupDto")]
                    [Validation(Required=false)]
                    public ListInstancesResponseBodyPageResultDataNodeInfoConfigBriefResourceGroupDto ConfigBriefResourceGroupDto { get; set; }
                    public class ListInstancesResponseBodyPageResultDataNodeInfoConfigBriefResourceGroupDto : TeaModel {
                        /// <summary>
                        /// <para>The resource group ID.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>rg-123456</para>
                        /// </summary>
                        [NameInMap("Id")]
                        [Validation(Required=false)]
                        public string Id { get; set; }

                        /// <summary>
                        /// <para>The resource group name.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Default resource group</para>
                        /// </summary>
                        [NameInMap("Name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                        /// <summary>
                        /// <para>The resource group status.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>NORMAL</para>
                        /// </summary>
                        [NameInMap("Status")]
                        [Validation(Required=false)]
                        public string Status { get; set; }

                    }

                    /// <summary>
                    /// <para>The creation time in the YYYY-MM-DD HH:mm:ss format.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2024-05-30 16:47:13</para>
                    /// </summary>
                    [NameInMap("CreateTime")]
                    [Validation(Required=false)]
                    public string CreateTime { get; set; }

                    /// <summary>
                    /// <para>The creator of the node.</para>
                    /// </summary>
                    [NameInMap("Creator")]
                    [Validation(Required=false)]
                    public ListInstancesResponseBodyPageResultDataNodeInfoCreator Creator { get; set; }
                    public class ListInstancesResponseBodyPageResultDataNodeInfoCreator : TeaModel {
                        /// <summary>
                        /// <para>The user ID.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>21313112</para>
                        /// </summary>
                        [NameInMap("Id")]
                        [Validation(Required=false)]
                        public string Id { get; set; }

                        /// <summary>
                        /// <para>The username.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>xx test</para>
                        /// </summary>
                        [NameInMap("Name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                    }

                    /// <summary>
                    /// <para>The description of the node.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>xx test</para>
                    /// </summary>
                    [NameInMap("Description")]
                    [Validation(Required=false)]
                    public string Description { get; set; }

                    /// <summary>
                    /// <para>The directory configuration.</para>
                    /// </summary>
                    [NameInMap("DirectoryConfig")]
                    [Validation(Required=false)]
                    public ListInstancesResponseBodyPageResultDataNodeInfoDirectoryConfig DirectoryConfig { get; set; }
                    public class ListInstancesResponseBodyPageResultDataNodeInfoDirectoryConfig : TeaModel {
                        /// <summary>
                        /// <para>The directory path.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>/Default directory</para>
                        /// </summary>
                        [NameInMap("Directory")]
                        [Validation(Required=false)]
                        public string Directory { get; set; }

                        /// <summary>
                        /// <para>The menu tree type, which is consistent with the enumeration defined in the resource subdomain.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>3</para>
                        /// </summary>
                        [NameInMap("TreeNodeCategory")]
                        [Validation(Required=false)]
                        public int? TreeNodeCategory { get; set; }

                    }

                    /// <summary>
                    /// <para>Specifies whether dry-run mode is enabled.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("DryRun")]
                    [Validation(Required=false)]
                    public bool? DryRun { get; set; }

                    /// <summary>
                    /// <para>The source of the node.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>DATA_PROCES</para>
                    /// </summary>
                    [NameInMap("From")]
                    [Validation(Required=false)]
                    public string From { get; set; }

                    /// <summary>
                    /// <para>Specifies whether the development environment is available.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("HasDev")]
                    [Validation(Required=false)]
                    public bool? HasDev { get; set; }

                    /// <summary>
                    /// <para>Specifies whether the production environment is available.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("HasProd")]
                    [Validation(Required=false)]
                    public bool? HasProd { get; set; }

                    /// <summary>
                    /// <para>HTTP path</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>/api/example</para>
                    /// </summary>
                    [NameInMap("HttpPath")]
                    [Validation(Required=false)]
                    public string HttpPath { get; set; }

                    /// <summary>
                    /// <para>The node ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>n_132331</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public string Id { get; set; }

                    /// <summary>
                    /// <para>The last modified time.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2024-05-30 16:47:13</para>
                    /// </summary>
                    [NameInMap("LastModifiedTime")]
                    [Validation(Required=false)]
                    public string LastModifiedTime { get; set; }

                    /// <summary>
                    /// <para>The modifier.</para>
                    /// </summary>
                    [NameInMap("Modifier")]
                    [Validation(Required=false)]
                    public ListInstancesResponseBodyPageResultDataNodeInfoModifier Modifier { get; set; }
                    public class ListInstancesResponseBodyPageResultDataNodeInfoModifier : TeaModel {
                        /// <summary>
                        /// <para>The username.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>21313112</para>
                        /// </summary>
                        [NameInMap("Id")]
                        [Validation(Required=false)]
                        public string Id { get; set; }

                        /// <summary>
                        /// <para>The username.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>xx test</para>
                        /// </summary>
                        [NameInMap("Name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                    }

                    /// <summary>
                    /// <para>The name of the node.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>xx test</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The task tag list.</para>
                    /// </summary>
                    [NameInMap("NodeTaskTagList")]
                    [Validation(Required=false)]
                    public List<ListInstancesResponseBodyPageResultDataNodeInfoNodeTaskTagList> NodeTaskTagList { get; set; }
                    public class ListInstancesResponseBodyPageResultDataNodeInfoNodeTaskTagList : TeaModel {
                        /// <summary>
                        /// <para>The tag ID.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>123</para>
                        /// </summary>
                        [NameInMap("TagId")]
                        [Validation(Required=false)]
                        public long? TagId { get; set; }

                        /// <summary>
                        /// <para>The task tag name.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Key task</para>
                        /// </summary>
                        [NameInMap("TaskTagName")]
                        [Validation(Required=false)]
                        public string TaskTagName { get; set; }

                    }

                    /// <summary>
                    /// <para>The output table information.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>[&quot;project.schema.table&quot;]</para>
                    /// </summary>
                    [NameInMap("OutputTables")]
                    [Validation(Required=false)]
                    public List<string> OutputTables { get; set; }

                    /// <summary>
                    /// <para>The owner.</para>
                    /// </summary>
                    [NameInMap("OwnerList")]
                    [Validation(Required=false)]
                    public List<ListInstancesResponseBodyPageResultDataNodeInfoOwnerList> OwnerList { get; set; }
                    public class ListInstancesResponseBodyPageResultDataNodeInfoOwnerList : TeaModel {
                        /// <summary>
                        /// <para>The user ID.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>21313112</para>
                        /// </summary>
                        [NameInMap("Id")]
                        [Validation(Required=false)]
                        public string Id { get; set; }

                        /// <summary>
                        /// <para>The username.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>xx test</para>
                        /// </summary>
                        [NameInMap("Name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                    }

                    /// <summary>
                    /// <para>The priorities. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>HIGHEST</description></item>
                    /// <item><description>HIGH</description></item>
                    /// <item><description>MIDDLE</description></item>
                    /// <item><description>LOW</description></item>
                    /// <item><description>LOWEST</description></item>
                    /// </list>
                    /// </summary>
                    [NameInMap("PriorityList")]
                    [Validation(Required=false)]
                    public List<string> PriorityList { get; set; }

                    /// <summary>
                    /// <para>The processing method.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>[&quot;SQL&quot;]</para>
                    /// </summary>
                    [NameInMap("ProcessWays")]
                    [Validation(Required=false)]
                    public List<string> ProcessWays { get; set; }

                    /// <summary>
                    /// <para>The project information.</para>
                    /// </summary>
                    [NameInMap("ProjectDTO")]
                    [Validation(Required=false)]
                    public ListInstancesResponseBodyPageResultDataNodeInfoProjectDTO ProjectDTO { get; set; }
                    public class ListInstancesResponseBodyPageResultDataNodeInfoProjectDTO : TeaModel {
                        /// <summary>
                        /// <para>The project mode.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>DEV</para>
                        /// </summary>
                        [NameInMap("ModeEnum")]
                        [Validation(Required=false)]
                        public string ModeEnum { get; set; }

                        /// <summary>
                        /// <para>The project ID.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>123456789</para>
                        /// </summary>
                        [NameInMap("ProjectId")]
                        [Validation(Required=false)]
                        public long? ProjectId { get; set; }

                        /// <summary>
                        /// <para>The project name.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Sample project</para>
                        /// </summary>
                        [NameInMap("ProjectName")]
                        [Validation(Required=false)]
                        public string ProjectName { get; set; }

                        /// <summary>
                        /// <para>The Chinese project name.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Sample project</para>
                        /// </summary>
                        [NameInMap("ProjectNameCn")]
                        [Validation(Required=false)]
                        public string ProjectNameCn { get; set; }

                        /// <summary>
                        /// <para>The project type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>NORMAL</para>
                        /// </summary>
                        [NameInMap("ProjectType")]
                        [Validation(Required=false)]
                        public string ProjectType { get; set; }

                    }

                    /// <summary>
                    /// <para>The resource groups used for running the node.</para>
                    /// </summary>
                    [NameInMap("ResourceGroupList")]
                    [Validation(Required=false)]
                    public List<string> ResourceGroupList { get; set; }

                    /// <summary>
                    /// <para>Specifies whether scheduling is paused.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("SchedulePaused")]
                    [Validation(Required=false)]
                    public bool? SchedulePaused { get; set; }

                    /// <summary>
                    /// <para>The scheduling period.</para>
                    /// </summary>
                    [NameInMap("SchedulePeriodList")]
                    [Validation(Required=false)]
                    public List<string> SchedulePeriodList { get; set; }

                    /// <summary>
                    /// <para>The source systems.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>[&quot;ODPS&quot;]</para>
                    /// </summary>
                    [NameInMap("SourceSystems")]
                    [Validation(Required=false)]
                    public List<string> SourceSystems { get; set; }

                    /// <summary>
                    /// <para>The sub-business types. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>MAX_COMPUTE_SQL</description></item>
                    /// <item><description>HIVE_SQL</description></item>
                    /// <item><description>SHELL</description></item>
                    /// <item><description>PYTHON</description></item>
                    /// <item><description>ONE_SERVICE_SQL</description></item>
                    /// <item><description>DATABASE_SQL</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>SHELL</para>
                    /// </summary>
                    [NameInMap("SubDetailType")]
                    [Validation(Required=false)]
                    public string SubDetailType { get; set; }

                    /// <summary>
                    /// <para>The tag information.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;originalTaskTag&quot;:&quot;mode=NORMAL&quot;}</para>
                    /// </summary>
                    [NameInMap("Tag")]
                    [Validation(Required=false)]
                    public string Tag { get; set; }

                    /// <summary>
                    /// <para>The task group.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Default task group</para>
                    /// </summary>
                    [NameInMap("TaskGroup")]
                    [Validation(Required=false)]
                    public string TaskGroup { get; set; }

                    /// <summary>
                    /// <para>The task tag ID list.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>[123]</para>
                    /// </summary>
                    [NameInMap("TaskTagIdList")]
                    [Validation(Required=false)]
                    public List<long?> TaskTagIdList { get; set; }

                    /// <summary>
                    /// <para>The tenant ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>30001011</para>
                    /// </summary>
                    [NameInMap("Tenant")]
                    [Validation(Required=false)]
                    public long? Tenant { get; set; }

                    /// <summary>
                    /// <para>The business type of the node. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>SCRIPT: script</description></item>
                    /// <item><description>LOGICAL_TABLE: logical table</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>DATA_PROCES</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

                /// <summary>
                /// <para>The number of retries, which is equal to the number of runs minus one.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("RetryTimes")]
                [Validation(Required=false)]
                public int? RetryTimes { get; set; }

                /// <summary>
                /// <para>Indicates whether the instance is scheduled within a scheduling period. The elements are true or false strings.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;true&quot;]</para>
                /// </summary>
                [NameInMap("ScheduleInPeriod")]
                [Validation(Required=false)]
                public List<string> ScheduleInPeriod { get; set; }

                /// <summary>
                /// <para>The execution start time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1767323045000</para>
                /// </summary>
                [NameInMap("StartExecuteTime")]
                [Validation(Required=false)]
                public long? StartExecuteTime { get; set; }

                /// <summary>
                /// <para>The instance status.</para>
                /// </summary>
                [NameInMap("StatusList")]
                [Validation(Required=false)]
                public List<string> StatusList { get; set; }

                /// <summary>
                /// <para>The type of the instance, such as data backfill, periodic, or manual.</para>
                /// 
                /// <b>Example:</b>
                /// <para>NORMAL</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The total number of records.</para>
            /// 
            /// <b>Example:</b>
            /// <para>107</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>75DD06F8-1661-5A6E-B0A6-7E23133BDC60</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
