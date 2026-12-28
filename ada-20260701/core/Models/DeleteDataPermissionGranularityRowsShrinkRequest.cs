// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class DeleteDataPermissionGranularityRowsShrinkRequest : TeaModel {
        /// <summary>
        /// <para>Optional. A JSON string array. Clears all authorization data for the specified business system user IDs. You must provide at least one of this parameter and Rows.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;emp_001&quot;,&quot;emp_002&quot;]</para>
        /// </summary>
        [NameInMap("CustomerUserIds")]
        [Validation(Required=false)]
        public string CustomerUserIdsShrink { get; set; }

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
        /// <para>Optional. If provided, the server additionally verifies the ownership relationship between the permission granularity and the permission integration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dpint_01j8example001</para>
        /// </summary>
        [NameInMap("IntegrationId")]
        [Validation(Required=false)]
        public string IntegrationId { get; set; }

        /// <summary>
        /// <para>Optional. A JSON array where each item contains customer_user_id and dimensions. You must provide at least one of this parameter and CustomerUserIds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;CustomerUserId&quot;:&quot;emp_001&quot;,&quot;Dimensions&quot;:{&quot;region_code&quot;:&quot;华东&quot;,&quot;brand_id&quot;:1001}}]</para>
        /// </summary>
        [NameInMap("Rows")]
        [Validation(Required=false)]
        public string RowsShrink { get; set; }

    }

}
