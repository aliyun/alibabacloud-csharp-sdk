// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class CreateDimTableRequest : TeaModel {
        /// <summary>
        /// <para>Required. Pass as a JSON object. Example: {&quot;BizObjectId&quot;:101,&quot;Name&quot;:&quot;dim_customer&quot;,&quot;DisplayName&quot;:&quot;Customer Dimension&quot;,&quot;PeriodType&quot;:&quot;DAY&quot;}. Replace the IDs, names, and expressions in the example with actual values.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Command")]
        [Validation(Required=false)]
        public CreateDimTableRequestCommand Command { get; set; }
        public class CreateDimTableRequestCommand : TeaModel {
            /// <summary>
            /// <para>Required. The ID of an online common, enumeration, or virtual business object in the current business unit. Do not pass a dimension table ID or a hierarchical business object.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>223387</para>
            /// </summary>
            [NameInMap("BizObjectId")]
            [Validation(Required=false)]
            public long? BizObjectId { get; set; }

            /// <summary>
            /// <para>Optional. The business meaning.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c21c3ac0an</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>Required. A non-empty Chinese name used for display in the product interface and search by name.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>联调c21c3ac0an</para>
            /// </summary>
            [NameInMap("DisplayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>Required and non-empty for enumeration dimensions. Omit this parameter for common and virtual dimensions. Do not pass a non-empty list. Each item contains Value and Description. Example: [{&quot;Value&quot;:&quot;1&quot;,&quot;Description&quot;:&quot;Valid&quot;}].</para>
            /// </summary>
            [NameInMap("EnumValues")]
            [Validation(Required=false)]
            public List<CreateDimTableRequestCommandEnumValues> EnumValues { get; set; }
            public class CreateDimTableRequestCommandEnumValues : TeaModel {
                /// <summary>
                /// <para>Required. The non-empty business meaning of the current enumeration value, such as &quot;Paid&quot;. Enter this separately from the description of the dimension itself.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Value A</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>Required. A non-empty and unique string for the enumeration value, such as &quot;1&quot;. Retain the original Value when updating the description of an existing value.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>A</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>Required. The complete English name. Use the table naming conventions of the destination project, include the required prefixes, and avoid duplicating existing table names.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dim_c21c3ac0an</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>Required for common dimensions. Valid values: DAY, HOUR, and MINUTE. The actual valid values depend on the project settings. Enumeration and virtual dimensions only use DAY. We recommend that you omit this parameter for enumeration and virtual dimensions. Default value: DAY.</para>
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
        /// <para>The operator ID.</para>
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
