// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class GenerateAppInstanceShareUrlForPartnerRequest : TeaModel {
        /// <summary>
        /// <para>Required. The business ID of the customer website instance, which starts with WS. Pass this parameter as an RPC query parameter. Use the same website ID for subsequent queries as the one used in the initial request.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WS20261216000000000001</para>
        /// </summary>
        [NameInMap("BizId")]
        [Validation(Required=false)]
        public string BizId { get; set; }

        /// <summary>
        /// <para>Optional. Omit this parameter for the initial build. For subsequent queries, pass the Module.PublishOrderId returned in the initial response. This is the PC preview publish order ID for the same website and is a 64-bit integer.</para>
        /// 
        /// <b>Example:</b>
        /// <para>801234567890123456</para>
        /// </summary>
        [NameInMap("PublishOrderId")]
        [Validation(Required=false)]
        public long? PublishOrderId { get; set; }

    }

}
