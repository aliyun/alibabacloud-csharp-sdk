// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class ReplaceDataPermissionUserGranularityRowsRequest : TeaModel {
        /// <summary>
        /// <para>Required. The ID of the business system user whose authorization data is to be overwritten.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>emp_001</para>
        /// </summary>
        [NameInMap("CustomerUserId")]
        [Validation(Required=false)]
        public string CustomerUserId { get; set; }

        /// <summary>
        /// <para>Required. The ID of the target permission granularity.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dpgran_01j8example001</para>
        /// </summary>
        [NameInMap("GranularityId")]
        [Validation(Required=false)]
        public string GranularityId { get; set; }

        /// <summary>
        /// <para>Optional. If specified, additionally verifies the ownership relationship between the permission granularity and the permission integration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dpint_01j8example001</para>
        /// </summary>
        [NameInMap("IntegrationId")]
        [Validation(Required=false)]
        public string IntegrationId { get; set; }

        /// <summary>
        /// <para>Required. A JSON array that supports 0 to 2,000 rows per request. Each item contains dimensions (a key-value object for each permission dimension) and an optional remark. Passing an empty array clears all authorizations for the user at this granularity.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Dimensions&quot;:{&quot;region_code&quot;:&quot;华东&quot;,&quot;brand_id&quot;:1001},&quot;Remark&quot;:&quot;华东大区全品牌&quot;}]</para>
        /// </summary>
        [NameInMap("Rows")]
        [Validation(Required=false)]
        public List<ReplaceDataPermissionUserGranularityRowsRequestRows> Rows { get; set; }
        public class ReplaceDataPermissionUserGranularityRowsRequestRows : TeaModel {
            /// <summary>
            /// <para>Required. Contains all permission dimension codes for the permission granularity and the corresponding authorization values. Text and 64-bit integers are supported.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;region_code&quot;:&quot;华东&quot;,&quot;brand_id&quot;:1001}</para>
            /// </summary>
            [NameInMap("Dimensions")]
            [Validation(Required=false)]
            public Dictionary<string, object> Dimensions { get; set; }

            /// <summary>
            /// <para>Optional. Used for list display and search. It is not used for permission filtering. Maximum length: 256 characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>All brands in East China region</para>
            /// </summary>
            [NameInMap("Remark")]
            [Validation(Required=false)]
            public string Remark { get; set; }

        }

    }

}
