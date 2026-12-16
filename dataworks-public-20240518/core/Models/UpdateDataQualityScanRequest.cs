// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class UpdateDataQualityScanRequest : TeaModel {
        /// <summary>
        /// <para>The compute engine used when the data quality scan runs. This parameter is optional. If you do not specify this parameter, the data source connection specified in the spec is used.</para>
        /// </summary>
        [NameInMap("ComputeResource")]
        [Validation(Required=false)]
        public UpdateDataQualityScanRequestComputeResource ComputeResource { get; set; }
        public class UpdateDataQualityScanRequestComputeResource : TeaModel {
            /// <summary>
            /// <para>The project environment to which the compute engine belongs. Valid values:</para>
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
            /// <para>auto_createAlertRule_Finished_1kUTk6</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The advanced settings for using the compute engine.</para>
            /// </summary>
            [NameInMap("Runtime")]
            [Validation(Required=false)]
            public UpdateDataQualityScanRequestComputeResourceRuntime Runtime { get; set; }
            public class UpdateDataQualityScanRequestComputeResourceRuntime : TeaModel {
                /// <summary>
                /// <para>The type of the engine. Only the E-MapReduce (EMR) compute engine supports this setting. Valid values:</para>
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
                /// <para>The advanced parameter settings for the Hive engine. Currently, you can only use mapreduce.job.queuename to specify a queue.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;mapreduce.job.queuename&quot;: &quot;dq_queue&quot;}</para>
                /// </summary>
                [NameInMap("HiveConf")]
                [Validation(Required=false)]
                public Dictionary<string, object> HiveConf { get; set; }

                /// <summary>
                /// <para>The advanced parameter settings for the Spark engine. Currently, you can only use spark.yarn.queue to specify a queue.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;spark.yarn.queue&quot;: &quot;dq_queue&quot;}</para>
                /// </summary>
                [NameInMap("SparkConf")]
                [Validation(Required=false)]
                public Dictionary<string, object> SparkConf { get; set; }

            }

        }

        /// <summary>
        /// <para>The description of the data quality scan.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Daily data quality scanning of ods tables.</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The hook configurations that take effect after the data quality scan finishes running.</para>
        /// </summary>
        [NameInMap("Hooks")]
        [Validation(Required=false)]
        public List<UpdateDataQualityScanRequestHooks> Hooks { get; set; }
        public class UpdateDataQualityScanRequestHooks : TeaModel {
            /// <summary>
            /// <para>The trigger condition of the hook. When this condition is met, the hook is triggered. Currently, only one expression syntax is supported:</para>
            /// <para>Specify multiple groups of rule severity levels and rule check statuses. For example, <c>results.any { r -&gt; r.status == \&quot;Fail\&quot; &amp;&amp; r.rule.severity == \&quot;Normal\&quot; || r.status == \&quot;Error\&quot; &amp;&amp; r.rule.severity == \&quot;High\&quot; || r.status == \&quot;Warn\&quot; &amp;&amp; r.rule.severity == \&quot;High\&quot; }</c> indicates that the condition is met if any of the executed rules meet the following criteria: a rule with a severity of Normal has a check status of Fail, a rule with a severity of High has a check status of Error, or a rule with a severity of High has a check status of Warn. The enum values for severity in the conditional expression are the same as those in the spec, and the enum values for status are the same as those in DataQualityResult.</para>
            /// 
            /// <b>Example:</b>
            /// <para>results.any { r -&gt; r.status == &quot;Fail&quot; &amp;&amp; r.rule.severity == &quot;Normal&quot; || r.status == &quot;Error&quot; &amp;&amp; r.rule.severity == &quot;High&quot; || r.status == &quot;Warn&quot; &amp;&amp; r.rule.severity == &quot;High&quot; }</para>
            /// </summary>
            [NameInMap("Condition")]
            [Validation(Required=false)]
            public string Condition { get; set; }

            /// <summary>
            /// <para>The type of the hook. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>BlockTaskInstance: Blocks the scheduling of the task instance.</description></item>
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
        /// <para>The ID of the data quality scan. You can obtain the ID from the <c>PageInfo.DataQualityScans[].Id</c> parameter returned by the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListDataQualityScans">ListDataQualityScans</a> operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10001</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>The name of the data quality scan.</para>
        /// 
        /// <b>Example:</b>
        /// <para>data_quality_scan_001</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The user ID of the owner of the data quality scan.</para>
        /// 
        /// <b>Example:</b>
        /// <para>231263586109857423</para>
        /// </summary>
        [NameInMap("Owner")]
        [Validation(Required=false)]
        public string Owner { get; set; }

        /// <summary>
        /// <para>The execution parameters defined for the data quality scan.</para>
        /// </summary>
        [NameInMap("Parameters")]
        [Validation(Required=false)]
        public List<UpdateDataQualityScanRequestParameters> Parameters { get; set; }
        public class UpdateDataQualityScanRequestParameters : TeaModel {
            /// <summary>
            /// <para>The name of the parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dt</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The value of the parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>$[yyyy-mm-dd-1]</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The ID of the DataWorks workspace to which the data quality scan belongs. You can call the <a href="https://help.aliyun.com/document_detail/2852607.html">ListProjects</a> operation to obtain the workspace ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>101</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

        /// <summary>
        /// <para>The resource group used when the data quality scan runs.</para>
        /// </summary>
        [NameInMap("RuntimeResource")]
        [Validation(Required=false)]
        public UpdateDataQualityScanRequestRuntimeResource RuntimeResource { get; set; }
        public class UpdateDataQualityScanRequestRuntimeResource : TeaModel {
            /// <summary>
            /// <para>The number of compute units (CUs) consumed by the runtime configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.25</para>
            /// </summary>
            [NameInMap("Cu")]
            [Validation(Required=false)]
            public float? Cu { get; set; }

            /// <summary>
            /// <para>The ID of the resource group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20315</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The ID of the image used in the task runtime configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>i-xxxxxx</para>
            /// </summary>
            [NameInMap("Image")]
            [Validation(Required=false)]
            public string Image { get; set; }

        }

        /// <summary>
        /// <para>The spec code of the data quality scan. This parameter is required. For more information, see <a href="https://help.aliyun.com/document_detail/2963394.html">Data quality spec configuration guide</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;datasets&quot;: [
        ///         {
        ///             &quot;type&quot;: &quot;Table&quot;,
        ///             &quot;dataSource&quot;: {
        ///                 &quot;name&quot;: &quot;odps_first&quot;,
        ///                 &quot;envType&quot;: &quot;Prod&quot;
        ///             },
        ///             &quot;tables&quot;: [
        ///                 &quot;ods_d_user_info&quot;
        ///             ],
        ///             &quot;filter&quot;: &quot;pt = $[yyyymmdd-1]&quot;
        ///         }
        ///     ],
        ///     &quot;rules&quot;: [
        ///         {
        ///             &quot;assertion&quot;: &quot;row_count &gt; 0&quot;
        ///         }, {
        ///             &quot;templateId&quot;: &quot;SYSTEM:field:null_value:fixed&quot;,
        ///             &quot;pass&quot;: &quot;when = 0&quot;,
        ///             &quot;name&quot;: &quot;The id cannot be empty.&quot;,
        ///             &quot;severity&quot;: &quot;High&quot;,
        ///              &quot;identity&quot;: &quot;a-customized-data-quality-rule-uuid&quot;
        ///         }
        ///     ]
        /// }</para>
        /// </summary>
        [NameInMap("Spec")]
        [Validation(Required=false)]
        public string Spec { get; set; }

        /// <summary>
        /// <para>The trigger settings for the data quality scan.</para>
        /// </summary>
        [NameInMap("Trigger")]
        [Validation(Required=false)]
        public UpdateDataQualityScanRequestTrigger Trigger { get; set; }
        public class UpdateDataQualityScanRequestTrigger : TeaModel {
            /// <summary>
            /// <para>The IDs of the scheduled tasks that trigger the data quality scan when the trigger method is set to BySchedule.</para>
            /// </summary>
            [NameInMap("TaskIds")]
            [Validation(Required=false)]
            public List<long?> TaskIds { get; set; }

            /// <summary>
            /// <para>The trigger method for the data quality scan. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>ByManual: Triggered manually. This is the default value.</description></item>
            /// <item><description>BySchedule: Triggered by a scheduled task instance.</description></item>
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

}
