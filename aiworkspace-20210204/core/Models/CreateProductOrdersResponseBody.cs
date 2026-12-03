// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AIWorkSpace20210204.Models
{
    public class CreateProductOrdersResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the product purchase request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3ed6a882-0d85-4dd8-ad36-cd8d74ab9fdb</para>
        /// </summary>
        [NameInMap("BuyProductRequestId")]
        [Validation(Required=false)]
        public string BuyProductRequestId { get; set; }

        /// <summary>
        /// <para>The message returned for the purchase.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Normal</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The ID of the purchase order.</para>
        /// 
        /// <b>Example:</b>
        /// <para>210292536260646</para>
        /// </summary>
        [NameInMap("OrderId")]
        [Validation(Required=false)]
        public string OrderId { get; set; }

        /// <summary>
        /// <para>The list of IDs of the successfully purchased products.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;PAI_share&quot;]</para>
        /// </summary>
        [NameInMap("ProductIds")]
        [Validation(Required=false)]
        public List<string> ProductIds { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ksdjf-jksd-*****slkdjf</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
