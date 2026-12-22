// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class UpdateAtomicIndexRequest : TeaModel {
        /// <summary>
        /// <para>Required. The ID of the native atomic metric returned by CreateAtomicIndex.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>223528</para>
        /// </summary>
        [NameInMap("AtomicIndexId")]
        [Validation(Required=false)]
        public long? AtomicIndexId { get; set; }

        /// <summary>
        /// <para>Required. Pass the value as a JSON object. Specify at least one item to be modified. Unpassed fields retain their original values. The following example uses an event fact table. Example: {&quot;Logics&quot;:[{&quot;ModelId&quot;:301,&quot;Expression&quot;:&quot;SUM(net_amount)&quot;,&quot;IsAccSum&quot;:true}]}. Replace the IDs, names, and expressions in the example with actual values.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Command")]
        [Validation(Required=false)]
        public UpdateAtomicIndexRequestCommand Command { get; set; }
        public class UpdateAtomicIndexRequestCommand : TeaModel {
            /// <summary>
            /// <para>Optional. Cannot be blank if specified. The data type of the metric result, such as BIGINT or DOUBLE. It must match the calculation result and the project engine.</para>
            /// 
            /// <b>Example:</b>
            /// <para>BIGINT</para>
            /// </summary>
            [NameInMap("DataType")]
            [Validation(Required=false)]
            public string DataType { get; set; }

            /// <summary>
            /// <para>Optional. The business meaning. If omitted, the current description is retained.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c21c3ac0aa</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>Optional. The new Chinese name. If you only modify the Chinese name, you must still retain other required parameters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Edit c21c3ac0aa</para>
            /// </summary>
            [NameInMap("DisplayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>Optional. If omitted, the original value is retained. If provided, it must be non-empty and completely replace the logic for each time granularity. Configure each time granularity only once. You must specify IsAccSum for each item, including false.</para>
            /// </summary>
            [NameInMap("Logics")]
            [Validation(Required=false)]
            public List<UpdateAtomicIndexRequestCommandLogics> Logics { get; set; }
            public class UpdateAtomicIndexRequestCommandLogics : TeaModel {
                /// <summary>
                /// <para>Required. The calculation expression based on the source field of this item, such as SUM(amount). Do not pass a complete SELECT statement.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>COUNT(rpc_amount)</para>
                /// </summary>
                [NameInMap("Expression")]
                [Validation(Required=false)]
                public string Expression { get; set; }

                /// <summary>
                /// <para>Required for each calculation logic. Pass the Boolean value true or false to specify whether the result can be accumulated. Do not omit this parameter instead of passing false.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("IsAccSum")]
                [Validation(Required=false)]
                public bool? IsAccSum { get; set; }

                /// <summary>
                /// <para>Required. For a business object, select its associated dimension table. For a business activity, select its associated fact table. Pass the ID of a submitted logical table that you have view permissions for. Configure one logic for each time granularity. Streaming tables are not supported.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223390</para>
                /// </summary>
                [NameInMap("ModelId")]
                [Validation(Required=false)]
                public long? ModelId { get; set; }

                /// <summary>
                /// <para>Optional for event fact tables. Required for process fact tables. Pass the ID of the submitted event time field of the table. Required for dimension tables and snapshot fact tables. Pass the ID of the statistical period identifier field, and specify TimeFormat.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223393</para>
                /// </summary>
                [NameInMap("TimeColumnId")]
                [Validation(Required=false)]
                public long? TimeColumnId { get; set; }

                /// <summary>
                /// <para>Required for dimension tables and snapshot fact tables. Specify the time format consistent with the data in TimeColumnId, such as yyyyMMdd. Optional for event and process fact tables.</para>
                /// 
                /// <b>Example:</b>
                /// <para>yyyy-MM-dd HH:mm:ss</para>
                /// </summary>
                [NameInMap("TimeFormat")]
                [Validation(Required=false)]
                public string TimeFormat { get; set; }

            }

            /// <summary>
            /// <para>Optional. The business caliber description of the metric, such as &quot;Statistics based on the actual paid amount of orders, excluding refunds&quot;. It is not used for calculation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Count the number of records with non-null joint debugging amounts</para>
            /// </summary>
            [NameInMap("MetricDefinition")]
            [Validation(Required=false)]
            public string MetricDefinition { get; set; }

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
