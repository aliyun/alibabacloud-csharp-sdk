// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ListDataQualityScansResponseBody : TeaModel {
        /// <summary>
        /// <para>The pagination information.</para>
        /// </summary>
        [NameInMap("PageInfo")]
        [Validation(Required=false)]
        public ListDataQualityScansResponseBodyPageInfo PageInfo { get; set; }
        public class ListDataQualityScansResponseBodyPageInfo : TeaModel {
            /// <summary>
            /// <para>The list of data quality checks.</para>
            /// </summary>
            [NameInMap("DataQualityScans")]
            [Validation(Required=false)]
            public List<ListDataQualityScansResponseBodyPageInfoDataQualityScans> DataQualityScans { get; set; }
            public class ListDataQualityScansResponseBodyPageInfoDataQualityScans : TeaModel {
                /// <summary>
                /// <para>The compute engine used when the data quality check runs. This parameter can be empty. If it is not specified, the data source connection specified in the spec is used.</para>
                /// </summary>
                [NameInMap("ComputeResource")]
                [Validation(Required=false)]
                public ListDataQualityScansResponseBodyPageInfoDataQualityScansComputeResource ComputeResource { get; set; }
                public class ListDataQualityScansResponseBodyPageInfoDataQualityScansComputeResource : TeaModel {
                    /// <summary>
                    /// <para>The workspace environment to which the compute engine belongs. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>Prod: production environment</description></item>
                    /// <item><description>Dev: development environment</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Prod</para>
                    /// </summary>
                    [NameInMap("EnvType")]
                    [Validation(Required=false)]
                    public string EnvType { get; set; }

                    /// <summary>
                    /// <para>The name of the compute engine, which serves as a unique identifier.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>emr_cluster_001</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The advanced settings for the runtime of the data quality check.</para>
                    /// </summary>
                    [NameInMap("Runtime")]
                    [Validation(Required=false)]
                    public ListDataQualityScansResponseBodyPageInfoDataQualityScansComputeResourceRuntime Runtime { get; set; }
                    public class ListDataQualityScansResponseBodyPageInfoDataQualityScansComputeResourceRuntime : TeaModel {
                        /// <summary>
                        /// <para>The type of the engine used. Only the E-MapReduce (EMR) compute engine supports this setting. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description>Hive: Hive SQL</description></item>
                        /// <item><description>Spark: Spark SQL</description></item>
                        /// <item><description>Kyuubi</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Hive</para>
                        /// </summary>
                        [NameInMap("Engine")]
                        [Validation(Required=false)]
                        public string Engine { get; set; }

                        /// <summary>
                        /// <para>The advanced parameter settings when the Hive engine is used. Currently, only the queue can be configured by using mapreduce.job.queuename.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>mapreduce.job.queuename=dq_queue</para>
                        /// </summary>
                        [NameInMap("HiveConf")]
                        [Validation(Required=false)]
                        public string HiveConf { get; set; }

                        /// <summary>
                        /// <para>The advanced parameter settings when the Spark engine is used. Currently, only the queue can be configured by using spark.yarn.queue.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>spark.yarn.queue=dq_queue</para>
                        /// </summary>
                        [NameInMap("SparkConf")]
                        [Validation(Required=false)]
                        public string SparkConf { get; set; }

                    }

                }

                /// <summary>
                /// <para>The creation time of the data quality check. The value is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1694512304000</para>
                /// </summary>
                [NameInMap("CreateTime")]
                [Validation(Required=false)]
                public long? CreateTime { get; set; }

                /// <summary>
                /// <para>The user who created the data quality check.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7892346529452</para>
                /// </summary>
                [NameInMap("CreateUser")]
                [Validation(Required=false)]
                public string CreateUser { get; set; }

                /// <summary>
                /// <para>The description of the data quality check task. The description can be up to 65,535 characters in length.</para>
                /// 
                /// <b>Example:</b>
                /// <para>This is a hourly run data quality evaluation plan.</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The hook configurations after the data quality check finishes running.</para>
                /// </summary>
                [NameInMap("Hooks")]
                [Validation(Required=false)]
                public List<ListDataQualityScansResponseBodyPageInfoDataQualityScansHooks> Hooks { get; set; }
                public class ListDataQualityScansResponseBodyPageInfoDataQualityScansHooks : TeaModel {
                    /// <summary>
                    /// <para>The trigger condition of the hook. When this condition is met, the hook is triggered. Currently, only one expression syntax is supported:</para>
                    /// <para>Specify multiple groups of rule severity levels and rule check statuses. For example, <c>results.any { r -&gt; r.status == \&quot;Fail\&quot; &amp;&amp; r.rule.severity == \&quot;Normal\&quot; || r.status == \&quot;Error\&quot; &amp;&amp; r.rule.severity == \&quot;High\&quot; || r.status == \&quot;Warn\&quot; &amp;&amp; r.rule.severity == \&quot;High\&quot; }</c> indicates that among the rules that execute, if the check result of a rule with the severity of Normal is Fail, the check result of a rule with the severity of High is Error, or the check result of a rule with the severity of High is Warn, the condition is met. The valid values of severity in the conditional expression are the same as those in the spec. The valid values of status are the same as those in DataQualityResult.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>results.any { r -&gt; r.status == &quot;Fail&quot; &amp;&amp; r.rule.severity == &quot;Normal&quot; || r.status == &quot;Error&quot; &amp;&amp; r.rule.severity == &quot;High&quot; || r.status == &quot;Warn&quot; &amp;&amp; r.rule.severity == &quot;High&quot; }</para>
                    /// </summary>
                    [NameInMap("Condition")]
                    [Validation(Required=false)]
                    public string Condition { get; set; }

                    /// <summary>
                    /// <para>The hook type. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>BlockTaskInstance: blocks the scheduling of the task instance.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>BlockTaskInstance</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

                /// <summary>
                /// <para>The data quality check ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>26433</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The update time of the data quality check. The value is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1731550150000</para>
                /// </summary>
                [NameInMap("ModifyTime")]
                [Validation(Required=false)]
                public long? ModifyTime { get; set; }

                /// <summary>
                /// <para>The user ID of the user who last updated the data quality check.</para>
                /// 
                /// <b>Example:</b>
                /// <para>23782382795249</para>
                /// </summary>
                [NameInMap("ModifyUser")]
                [Validation(Required=false)]
                public string ModifyUser { get; set; }

                /// <summary>
                /// <para>The name of the data quality check task. The name can contain digits, letters, Chinese characters, and half-width or full-width punctuation marks. It can be up to 255 characters in length.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Hourly partition quality monitoring</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The user ID of the owner of the data quality check.</para>
                /// 
                /// <b>Example:</b>
                /// <para>23782382795249</para>
                /// </summary>
                [NameInMap("Owner")]
                [Validation(Required=false)]
                public string Owner { get; set; }

                /// <summary>
                /// <para>The execution parameters of the data quality check.</para>
                /// </summary>
                [NameInMap("Parameters")]
                [Validation(Required=false)]
                public List<ListDataQualityScansResponseBodyPageInfoDataQualityScansParameters> Parameters { get; set; }
                public class ListDataQualityScansResponseBodyPageInfoDataQualityScansParameters : TeaModel {
                    /// <summary>
                    /// <para>The parameter name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>dt</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The parameter value.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>$[yyyy-mm-dd-1]</para>
                    /// </summary>
                    [NameInMap("Value")]
                    [Validation(Required=false)]
                    public string Value { get; set; }

                }

                /// <summary>
                /// <para>The project ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>59094</para>
                /// </summary>
                [NameInMap("ProjectId")]
                [Validation(Required=false)]
                public long? ProjectId { get; set; }

                /// <summary>
                /// <para>The resource group used when the data quality check runs.</para>
                /// </summary>
                [NameInMap("RuntimeResource")]
                [Validation(Required=false)]
                public ListDataQualityScansResponseBodyPageInfoDataQualityScansRuntimeResource RuntimeResource { get; set; }
                public class ListDataQualityScansResponseBodyPageInfoDataQualityScansRuntimeResource : TeaModel {
                    /// <summary>
                    /// <para>The number of compute units (CUs) consumed by the task runtime configuration.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.25</para>
                    /// </summary>
                    [NameInMap("Cu")]
                    [Validation(Required=false)]
                    public float? Cu { get; set; }

                    /// <summary>
                    /// <para>The resource group ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Serverless_resource_group_xxxxx</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public string Id { get; set; }

                    /// <summary>
                    /// <para>The image ID of the task runtime configuration.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>i-xxxxx</para>
                    /// </summary>
                    [NameInMap("Image")]
                    [Validation(Required=false)]
                    public string Image { get; set; }

                }

                /// <summary>
                /// <para>The trigger settings of the data quality check.</para>
                /// </summary>
                [NameInMap("Trigger")]
                [Validation(Required=false)]
                public ListDataQualityScansResponseBodyPageInfoDataQualityScansTrigger Trigger { get; set; }
                public class ListDataQualityScansResponseBodyPageInfoDataQualityScansTrigger : TeaModel {
                    /// <summary>
                    /// <para>The IDs of the scheduled tasks that trigger the data quality check when the trigger method is set to BySchedule.</para>
                    /// </summary>
                    [NameInMap("TaskIds")]
                    [Validation(Required=false)]
                    public List<long?> TaskIds { get; set; }

                    /// <summary>
                    /// <para>The trigger method of the data quality check. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>ByManual: manual trigger. This is the default value.</description></item>
                    /// <item><description>BySchedule: scheduled task instance trigger.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>BySchedule</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

            }

            /// <summary>
            /// <para>The page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PageNumber")]
            [Validation(Required=false)]
            public int? PageNumber { get; set; }

            /// <summary>
            /// <para>The number of entries per page. Default value: 10.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of data quality checks that meet the query conditions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0bc14115***159376359</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
