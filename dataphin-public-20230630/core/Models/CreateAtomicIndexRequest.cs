// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class CreateAtomicIndexRequest : TeaModel {
        /// <summary>
        /// <para>Required. Pass as a JSON object. The following example uses an event fact table. Example: {&quot;Name&quot;:&quot;pay_amount&quot;,&quot;DisplayName&quot;:&quot;Payment amount&quot;,&quot;BizEntityId&quot;:202,&quot;DataType&quot;:&quot;DOUBLE&quot;,&quot;Logics&quot;:[{&quot;ModelId&quot;:301,&quot;Expression&quot;:&quot;SUM(amount)&quot;,&quot;IsAccSum&quot;:true}]}. Replace the IDs, names, and expressions in the example with actual values.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Command")]
        [Validation(Required=false)]
        public CreateAtomicIndexRequestCommand Command { get; set; }
        public class CreateAtomicIndexRequestCommand : TeaModel {
            /// <summary>
            /// <para>Required. The ID of the online business object or business activity in the current business unit. Dimension tables are used when a business object is selected, and fact tables are used when a business activity is selected.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>223386</para>
            /// </summary>
            [NameInMap("BizEntityId")]
            [Validation(Required=false)]
            public long? BizEntityId { get; set; }

            /// <summary>
            /// <para>Required. The data type of the metric result, such as BIGINT or DOUBLE. It must match the computing result and the project engine.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>BIGINT</para>
            /// </summary>
            [NameInMap("DataType")]
            [Validation(Required=false)]
            public string DataType { get; set; }

            /// <summary>
            /// <para>Optional. The business meaning of the metric.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c21c3ac0aa</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>Required. A non-empty Chinese name used for display in the product console and search by name.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Integration test c21c3ac0aa</para>
            /// </summary>
            [NameInMap("DisplayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>Required. A non-empty array. Configure each time granularity only once. You must specify IsAccSum for each item, including false.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Logics")]
            [Validation(Required=false)]
            public List<CreateAtomicIndexRequestCommandLogics> Logics { get; set; }
            public class CreateAtomicIndexRequestCommandLogics : TeaModel {
                /// <summary>
                /// <para>Required. The computing expression based on the source field of this item, such as SUM(amount). Do not pass a complete SELECT statement.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SUM(rpc_amount)</para>
                /// </summary>
                [NameInMap("Expression")]
                [Validation(Required=false)]
                public string Expression { get; set; }

                /// <summary>
                /// <para>Required for each computing logic. Pass a Boolean value of true or false to indicate whether the result can be accumulated. Do not omit this parameter instead of passing false.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("IsAccSum")]
                [Validation(Required=false)]
                public bool? IsAccSum { get; set; }

                /// <summary>
                /// <para>Required. Select the associated dimension table for a business object, and the associated fact table for a business activity. Pass the ID of a submitted logical table that you have view permissions for. Configure one logic for each time granularity. Streaming tables are not supported.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223390</para>
                /// </summary>
                [NameInMap("ModelId")]
                [Validation(Required=false)]
                public long? ModelId { get; set; }

                /// <summary>
                /// <para>Optional for event fact tables. Required for process fact tables. Pass the ID of the submitted event time field of the table. Required for dimension tables and snapshot fact tables. Pass the ID of the statistical period identifier field and specify TimeFormat.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223393</para>
                /// </summary>
                [NameInMap("TimeColumnId")]
                [Validation(Required=false)]
                public long? TimeColumnId { get; set; }

                /// <summary>
                /// <para>Required for dimension tables and snapshot fact tables. Specify a time format that matches the data in TimeColumnId, such as yyyyMMdd. Optional for event and process fact tables.</para>
                /// 
                /// <b>Example:</b>
                /// <para>yyyy-MM-dd HH:mm:ss</para>
                /// </summary>
                [NameInMap("TimeFormat")]
                [Validation(Required=false)]
                public string TimeFormat { get; set; }

            }

            /// <summary>
            /// <para>Optional. The business definition of the metric, such as &quot;Calculated based on the actual paid amount of orders, excluding refunds&quot;. It is not used for execution.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Total integration test amount</para>
            /// </summary>
            [NameInMap("MetricDefinition")]
            [Validation(Required=false)]
            public string MetricDefinition { get; set; }

            /// <summary>
            /// <para>Required. The full English name. Use a unique English name that complies with naming conventions. Use the English name for subsequent expression references.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c21c3ac0aa</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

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
        /// <para>Required. The positive integer ID of the destination project. Basic mode operates on the production environment, and standard mode operates on the development environment. You do not need to specify Env.</para>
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
