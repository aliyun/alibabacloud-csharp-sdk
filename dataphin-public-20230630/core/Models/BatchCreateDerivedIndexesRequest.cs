// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class BatchCreateDerivedIndexesRequest : TeaModel {
        /// <summary>
        /// <para>Required. The JSON object. The following example uses a common atomic metric and a business condition to calculate statistics across the entire table. Example: {&quot;Items&quot;:[{&quot;Name&quot;:&quot;paid_amount_1d&quot;,&quot;DisplayName&quot;:&quot;Payment amount in the last day&quot;,&quot;AtomicIndexId&quot;:501,&quot;StatPeriodId&quot;:601,&quot;Parents&quot;:[{&quot;AtomicIndexId&quot;:501,&quot;BizConditionId&quot;:701}]}]}. Replace the IDs, names, and expressions in the example with actual values.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Command")]
        [Validation(Required=false)]
        public BatchCreateDerivedIndexesRequestCommand Command { get; set; }
        public class BatchCreateDerivedIndexesRequestCommand : TeaModel {
            /// <summary>
            /// <para>Required. The non-empty array of derived metric definitions. The array cannot contain null values. All items are written to the same project. Each item independently selects an atomic metric and a statistical period. The data type inherits the data type of the selected atomic metric. The results correspond to the input by array index.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Items")]
            [Validation(Required=false)]
            public List<BatchCreateDerivedIndexesRequestCommandItems> Items { get; set; }
            public class BatchCreateDerivedIndexesRequestCommandItems : TeaModel {
                /// <summary>
                /// <para>Required. The ID of the submitted atomic metric to be calculated for this item. It must be consistent with the input parameter of GetDerivedIndexOptions. You can select a native or derived atomic metric.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223528</para>
                /// </summary>
                [NameInMap("AtomicIndexId")]
                [Validation(Required=false)]
                public long? AtomicIndexId { get; set; }

                /// <summary>
                /// <para>Optional. The business meaning of the metric.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c21c3ac0ad</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>Required. The non-empty Chinese display name. It is used for display in the product console and for name-based search.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>联调c21c3ac0ad</para>
                /// </summary>
                [NameInMap("DisplayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>Optional. The business definition description of the metric, such as &quot;Calculated based on the actual payment amount of orders, excluding refunds&quot;. It is not used to execute calculations.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Calculate the metric value for the last day by common dimension</para>
                /// </summary>
                [NameInMap("MetricDefinition")]
                [Validation(Required=false)]
                public string MetricDefinition { get; set; }

                /// <summary>
                /// <para>Required. The full English name. Each derived metric must be named individually. Use different names within the same batch.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c21c3ac0ad</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>Optional. The parent items. If omitted or set to [], it indicates full-table statistics without conditions. Fill in the items separately according to the sources returned by GetDerivedIndexOptions. When selecting dimensions, the dimension IDs and role sets of all sources must be consistent, but the statistical paths can be different.</para>
                /// </summary>
                [NameInMap("Parents")]
                [Validation(Required=false)]
                public List<BatchCreateDerivedIndexesRequestCommandItemsParents> Parents { get; set; }
                public class BatchCreateDerivedIndexesRequestCommandItemsParents : TeaModel {
                    /// <summary>
                    /// <para>Required for each source. The corresponding Parents[].AtomicIndexId returned by GetDerivedIndexOptions. The same source can only appear once. For derived atomic metrics, you must specify the actual source IDs separately.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223528</para>
                    /// </summary>
                    [NameInMap("AtomicIndexId")]
                    [Validation(Required=false)]
                    public long? AtomicIndexId { get; set; }

                    /// <summary>
                    /// <para>Optional. The business condition ID. You can select at most one business condition for each source. You can only use the BizConditionId from the BizConditions list of the same source. If omitted, no condition is applied to the source.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>223532</para>
                    /// </summary>
                    [NameInMap("BizConditionId")]
                    [Validation(Required=false)]
                    public long? BizConditionId { get; set; }

                    /// <summary>
                    /// <para>Optional. The dimensions. If omitted or set to [], it indicates that this source is not divided by dimension. For multiple sources, you must select the same combination of dimensions and roles. The same dimension and role cannot be repeated.</para>
                    /// </summary>
                    [NameInMap("Dimensions")]
                    [Validation(Required=false)]
                    public List<BatchCreateDerivedIndexesRequestCommandItemsParentsDimensions> Dimensions { get; set; }
                    public class BatchCreateDerivedIndexesRequestCommandItemsParentsDimensions : TeaModel {
                        /// <summary>
                        /// <para>Required for each dimension. The dimension table ID, which is obtained from Dimensions[].ModelId of the current source.</para>
                        /// <para>This parameter is required.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>223396</para>
                        /// </summary>
                        [NameInMap("ModelId")]
                        [Validation(Required=false)]
                        public long? ModelId { get; set; }

                        /// <summary>
                        /// <para>Optional. The path. Copy Paths[].Path from the source as is. This parameter is required only when the path cannot be uniquely determined by ModelId and Role. Do not concatenate the path manually.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>fct_c21c3ac0af.dim_c21c3ac0an</para>
                        /// </summary>
                        [NameInMap("Path")]
                        [Validation(Required=false)]
                        public string Path { get; set; }

                        /// <summary>
                        /// <para>Optional. The role. Use the original value of the corresponding Paths[].Role. Pass this parameter to eliminate ambiguity when a dimension has multiple roles. You cannot use the Chinese name of the role.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>dim_c21c3ac0an</para>
                        /// </summary>
                        [NameInMap("Role")]
                        [Validation(Required=false)]
                        public string Role { get; set; }

                    }

                }

                /// <summary>
                /// <para>Required. The statistical period ID obtained from ListStatPeriods. It must be consistent with the period used to query candidate configurations for this item. Do not pass enumeration names such as DAY.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>120024</para>
                /// </summary>
                [NameInMap("StatPeriodId")]
                [Validation(Required=false)]
                public long? StatPeriodId { get; set; }

            }

        }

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
        /// <para>Required. The positive integer ID of the target project. In Basic mode, operations are performed in the production environment. In Standard mode, operations are performed in the development environment. You do not need to pass the Env parameter.</para>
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
