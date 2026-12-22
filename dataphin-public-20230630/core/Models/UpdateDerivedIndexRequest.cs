// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class UpdateDerivedIndexRequest : TeaModel {
        /// <summary>
        /// <para>Required. Pass this parameter as a JSON object. Specify at least one field to modify. Unspecified fields retain their original values. Example: {&quot;MetricDefinition&quot;:&quot;Statistics by actual paid amount&quot;}. Replace the IDs, names, and expressions in the example with actual values.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Command")]
        [Validation(Required=false)]
        public UpdateDerivedIndexRequestCommand Command { get; set; }
        public class UpdateDerivedIndexRequestCommand : TeaModel {
            /// <summary>
            /// <para>Optional. The business meaning of the metric. If omitted, the current description is retained. Maximum length: 1,000 characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Debug c21c3ac0ad</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>Optional. The new Chinese name. If you only modify the Chinese name, you must still provide other required parameters. Maximum length: 128 characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Update c21c3ac0ad</para>
            /// </summary>
            [NameInMap("DisplayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>Optional. The business definition of the metric, such as &quot;Statistics by actual paid amount of orders, excluding refunds&quot;. This field is not used for calculation. Maximum length: 1,000 characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Definition c21c3ac0ad</para>
            /// </summary>
            [NameInMap("MetricDefinition")]
            [Validation(Required=false)]
            public string MetricDefinition { get; set; }

            /// <summary>
            /// <para>Optional. If omitted, the original filters are retained. If provided, it replaces the filters for all sources. An empty array [] clears all filters, and sources not listed will also have their filters cleared. This does not change dimensions and statistical paths.</para>
            /// </summary>
            [NameInMap("Parents")]
            [Validation(Required=false)]
            public List<UpdateDerivedIndexRequestCommandParents> Parents { get; set; }
            public class UpdateDerivedIndexRequestCommandParents : TeaModel {
                /// <summary>
                /// <para>Required for each source. Pass the corresponding Parents[].AtomicIndexId returned by GetDerivedIndexOptions. Each source can appear only once. For derived atomic metrics, you must specify the actual source IDs separately.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223528</para>
                /// </summary>
                [NameInMap("AtomicIndexId")]
                [Validation(Required=false)]
                public long? AtomicIndexId { get; set; }

                /// <summary>
                /// <para>You can select at most one business filter for each source. You can only use a BizConditionId from the BizConditions list of the same source. If Parents is provided, leaving this field empty or omitting the source clears its original filter.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223544</para>
                /// </summary>
                [NameInMap("BizConditionId")]
                [Validation(Required=false)]
                public long? BizConditionId { get; set; }

            }

            /// <summary>
            /// <para>Optional. Updates the existing scheduling configuration as needed. Omitted sub-fields retain their original values. You must provide at least one scheduling field to modify the schedule.</para>
            /// </summary>
            [NameInMap("Schedule")]
            [Validation(Required=false)]
            public UpdateDerivedIndexRequestCommandSchedule Schedule { get; set; }
            public class UpdateDerivedIndexRequestCommandSchedule : TeaModel {
                /// <summary>
                /// <para>Optional. The cron expression for scheduling the derived metric. It must match the scheduling period set in this request. If the period is not modified, it must match the original period. If omitted, the original expression is retained.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0 0 0 * * ?</para>
                /// </summary>
                [NameInMap("CronExpression")]
                [Validation(Required=false)]
                public string CronExpression { get; set; }

                /// <summary>
                /// <para>Optional. The scheduling period of the derived metric. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>DAILY: Daily.</description></item>
                /// <item><description>HOURLY: Hourly.</description></item>
                /// <item><description>MINUTELY: Minutely.
                /// When adjusting the period, you must also provide a CronExpression that matches the new period. If omitted, the original period is retained.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>DAILY</para>
                /// </summary>
                [NameInMap("ScheduleIntervalType")]
                [Validation(Required=false)]
                public string ScheduleIntervalType { get; set; }

            }

        }

        /// <summary>
        /// <para>Required. The ID of a single automatically calculated derived metric. Obtain this value from Data.Items[].DerivedIndexId in the response of BatchCreateDerivedIndexes or from ListDerivedIndex.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>223556</para>
        /// </summary>
        [NameInMap("DerivedIndexId")]
        [Validation(Required=false)]
        public long? DerivedIndexId { get; set; }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpTenantId")]
        [Validation(Required=false)]
        public long? OpTenantId { get; set; }

        /// <summary>
        /// <para>The ID of the operator.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpUserId")]
        [Validation(Required=false)]
        public string OpUserId { get; set; }

        /// <summary>
        /// <para>Required. The positive integer ID of the target project. In basic mode, operations are performed in the production environment. In standard mode, operations are performed in the development environment. You do not need to specify the Env parameter.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7308813864180736</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

    }

}
