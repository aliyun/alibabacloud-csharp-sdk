// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class UpsertDataPermissionGranularityRowsRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the target permission granularity. This parameter is required.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dpgran_01j8example001</para>
        /// </summary>
        [NameInMap("GranularityId")]
        [Validation(Required=false)]
        public string GranularityId { get; set; }

        /// <summary>
        /// <para>The ID of the permission integration. This parameter is optional. If specified, the server additionally verifies the ownership relationship between the permission granularity and the permission integration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dpint_01j8example001</para>
        /// </summary>
        [NameInMap("IntegrationId")]
        [Validation(Required=false)]
        public string IntegrationId { get; set; }

        /// <summary>
        /// <para>The JSON array of authorization data rows to be written. This parameter is required. A single request supports 1 to 1,000 rows. Each item includes the customer user ID, dimensions (the key-value object for permission dimensions), and an optional remark.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;CustomerUserId&quot;:&quot;emp_001&quot;,&quot;Dimensions&quot;:{&quot;region_code&quot;:&quot;华东&quot;,&quot;brand_id&quot;:1001},&quot;Remark&quot;:&quot;华东大区门店授权&quot;}]</para>
        /// </summary>
        [NameInMap("Rows")]
        [Validation(Required=false)]
        public List<UpsertDataPermissionGranularityRowsRequestRows> Rows { get; set; }
        public class UpsertDataPermissionGranularityRowsRequestRows : TeaModel {
            /// <summary>
            /// <para>The user identifier in the business system. This parameter is required. The value must be 1 to 256 characters in length.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>emp_001</para>
            /// </summary>
            [NameInMap("CustomerUserId")]
            [Validation(Required=false)]
            public string CustomerUserId { get; set; }

            /// <summary>
            /// <para>The key-value object for permission dimensions. This parameter is required. It contains all permission dimension codes for the permission granularity and the corresponding authorization values. Text and 64-bit integers are supported.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;region_code&quot;:&quot;华东&quot;,&quot;brand_id&quot;:1001}</para>
            /// </summary>
            [NameInMap("Dimensions")]
            [Validation(Required=false)]
            public Dictionary<string, object> Dimensions { get; set; }

            /// <summary>
            /// <para>The remark. This parameter is optional. It is used for list display and search positioning, and does not participate in permission filtering. The value can be up to 256 characters in length.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Store authorization for the East China region</para>
            /// </summary>
            [NameInMap("Remark")]
            [Validation(Required=false)]
            public string Remark { get; set; }

        }

    }

}
