// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class CreateFactTableRequest : TeaModel {
        /// <summary>
        /// <para>Required. Pass this parameter as a JSON object. Example: {&quot;BizProcessId&quot;:202,&quot;Name&quot;:&quot;fct_payment&quot;,&quot;DisplayName&quot;:&quot;Payment fact table&quot;,&quot;PeriodType&quot;:&quot;DAY&quot;}. Replace the IDs, names, and expressions in the example with actual values.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Command")]
        [Validation(Required=false)]
        public CreateFactTableRequestCommand Command { get; set; }
        public class CreateFactTableRequestCommand : TeaModel {
            /// <summary>
            /// <para>Required. The ID of a single online event, snapshot, or process business activity in the current business unit. Combining multiple business activities to create a multi-transaction fact table is not supported.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>223386</para>
            /// </summary>
            [NameInMap("BizProcessId")]
            [Validation(Required=false)]
            public long? BizProcessId { get; set; }

            /// <summary>
            /// <para>Optional. The business meaning of the fact table.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c21c3ac0af</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>Required. The non-empty Chinese name. This name is displayed in the product console and used for name-based searches.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>联调c21c3ac0af</para>
            /// </summary>
            [NameInMap("DisplayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>Required. The full English name. Follow the table naming conventions of the target project and include the required prefixes to avoid name conflicts with existing tables.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>fct_c21c3ac0af</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>Required. The time granularity. For event and snapshot tables, valid values are DAY, HOUR, and MINUTE. For process tables, only DAY is supported. AnalyticDB for PostgreSQL, OushuDB, and GaussDB support only DAY. SelectDB and Doris do not support MINUTE.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DAY</para>
            /// </summary>
            [NameInMap("PeriodType")]
            [Validation(Required=false)]
            public string PeriodType { get; set; }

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
        /// <para>The operator user ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpUserId")]
        [Validation(Required=false)]
        public string OpUserId { get; set; }

        /// <summary>
        /// <para>Required. The positive integer ID of the target project. In Basic mode, operations are performed in the production environment. In Standard mode, operations are performed in the development environment. You do not need to specify the Env parameter.</para>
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
