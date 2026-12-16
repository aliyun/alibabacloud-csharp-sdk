// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetDataQualityScanResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the data quality scan.</para>
        /// </summary>
        [NameInMap("DataQualityScan")]
        [Validation(Required=false)]
        public GetDataQualityScanResponseBodyDataQualityScan DataQualityScan { get; set; }
        public class GetDataQualityScanResponseBodyDataQualityScan : TeaModel {
            /// <summary>
            /// <para>The compute engine used when the data quality scan runs. This parameter can be left empty. If it is not specified, the data source connection specified in the spec is used.</para>
            /// </summary>
            [NameInMap("ComputeResource")]
            [Validation(Required=false)]
            public GetDataQualityScanResponseBodyDataQualityScanComputeResource ComputeResource { get; set; }
            public class GetDataQualityScanResponseBodyDataQualityScanComputeResource : TeaModel {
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
                /// <para>polardb_to_holo</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The additional settings for the data quality scan at runtime.</para>
                /// </summary>
                [NameInMap("Runtime")]
                [Validation(Required=false)]
                public GetDataQualityScanResponseBodyDataQualityScanComputeResourceRuntime Runtime { get; set; }
                public class GetDataQualityScanResponseBodyDataQualityScanComputeResourceRuntime : TeaModel {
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
                    /// <para>The additional parameter settings when the Hive engine is used. Currently, only the queue can be configured by using mapreduce.job.queuename.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;mapreduce.job.queuename&quot;: &quot;dq_queue&quot;}</para>
                    /// </summary>
                    [NameInMap("HiveConf")]
                    [Validation(Required=false)]
                    public Dictionary<string, object> HiveConf { get; set; }

                    /// <summary>
                    /// <para>The additional parameter settings when the Spark engine is used. Currently, only the queue can be configured by using spark.yarn.queue.</para>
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
            /// <para>The time when the data quality scan was created. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1731550150000</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public long? CreateTime { get; set; }

            /// <summary>
            /// <para>The ID of the user who created the data quality scan.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2374924198591250</para>
            /// </summary>
            [NameInMap("CreateUser")]
            [Validation(Required=false)]
            public string CreateUser { get; set; }

            /// <summary>
            /// <para>The description of the data quality scan.</para>
            /// 
            /// <b>Example:</b>
            /// <para>aily data quality scanning of ods tables.</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The hook configuration after the data quality scan finishes running.</para>
            /// </summary>
            [NameInMap("Hooks")]
            [Validation(Required=false)]
            public List<GetDataQualityScanResponseBodyDataQualityScanHooks> Hooks { get; set; }
            public class GetDataQualityScanResponseBodyDataQualityScanHooks : TeaModel {
                /// <summary>
                /// <para>The trigger condition of the hook. When this condition is met, the hook is triggered. Currently, only one expression syntax is supported:</para>
                /// <list type="bullet">
                /// <item><description>Specify multiple groups of rule severity levels and rule check statuses. For example, <c>results.any { r -&gt; r.status == \&quot;Fail\&quot; &amp;&amp; r.rule.severity == \&quot;Normal\&quot; || r.status == \&quot;Error\&quot; &amp;&amp; r.rule.severity == \&quot;High\&quot; || r.status == \&quot;Warn\&quot; &amp;&amp; r.rule.severity == \&quot;High\&quot; }</c> indicates that when you execute the rules, if the check result of a rule with the severity of Normal is Fail, the check result of a rule with the severity of High is Error, or the check result of a rule with the severity of High is Warn, the condition is met. The enumerations of severity in the conditional expression are consistent with those in the spec, and the enumerations of status are consistent with those in DataQualityResult.</description></item>
                /// </list>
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
                /// <item><description>BlockTaskInstance: blocks the scheduling of the node instance.</description></item>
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
            /// <para>The ID of the data quality scan.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10001</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>The time when the data quality scan was last modified. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1731550150000</para>
            /// </summary>
            [NameInMap("ModifyTime")]
            [Validation(Required=false)]
            public long? ModifyTime { get; set; }

            /// <summary>
            /// <para>The ID of the user who last modified the data quality scan.</para>
            /// 
            /// <b>Example:</b>
            /// <para>23482597582479</para>
            /// </summary>
            [NameInMap("ModifyUser")]
            [Validation(Required=false)]
            public string ModifyUser { get; set; }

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
            /// <para>The ID of the owner of the data quality scan.</para>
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
            public List<GetDataQualityScanResponseBodyDataQualityScanParameters> Parameters { get; set; }
            public class GetDataQualityScanResponseBodyDataQualityScanParameters : TeaModel {
                /// <summary>
                /// <para>The name of the parameter.</para>
                /// 
                /// <b>Example:</b>
                /// <para>e2e_autolabel</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The value of the parameter.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The ID of the DataWorks workspace to which the data quality scan belongs. You can obtain the workspace ID by calling the <a href="https://help.aliyun.com/document_detail/2780068.html">ListProjects</a> operation.</para>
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
            public GetDataQualityScanResponseBodyDataQualityScanRuntimeResource RuntimeResource { get; set; }
            public class GetDataQualityScanResponseBodyDataQualityScanRuntimeResource : TeaModel {
                /// <summary>
                /// <para>The reserved compute units (CUs) of the resource group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("Cu")]
                [Validation(Required=false)]
                public float? Cu { get; set; }

                /// <summary>
                /// <para>The ID of the resource group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>122878</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The ID of the image used for the runtime configuration.</para>
                /// 
                /// <b>Example:</b>
                /// <para>hp-tlp-e2e-repo-registry-vpc.cn-heyuan-acdr-1.cr.aliyuncs.com/hp-service/worker:9b28b6d-202506091008</para>
                /// </summary>
                [NameInMap("Image")]
                [Validation(Required=false)]
                public string Image { get; set; }

            }

            /// <summary>
            /// <para>The spec code of the data quality scan. For more information, see <a href="https://help.aliyun.com/document_detail/2963394.html">Data quality spec configuration</a>.</para>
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
            /// <para>The trigger configuration of the data quality scan.</para>
            /// </summary>
            [NameInMap("Trigger")]
            [Validation(Required=false)]
            public GetDataQualityScanResponseBodyDataQualityScanTrigger Trigger { get; set; }
            public class GetDataQualityScanResponseBodyDataQualityScanTrigger : TeaModel {
                /// <summary>
                /// <para>The IDs of the scheduled nodes that trigger the data quality scan when the trigger method is set to BySchedule.</para>
                /// </summary>
                [NameInMap("TaskIds")]
                [Validation(Required=false)]
                public List<long?> TaskIds { get; set; }

                /// <summary>
                /// <para>The trigger method of the data quality scan. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>ByManual: manually triggered, which is the default value.</description></item>
                /// <item><description>BySchedule: triggered by a scheduled node instance.</description></item>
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
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>204EAF68-CCE3-5112-8DA0-E7A60F02XXXX</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
