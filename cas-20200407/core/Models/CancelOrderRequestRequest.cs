// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cas20200407.Models
{
    public class CancelOrderRequestRequest : TeaModel {
        /// <summary>
        /// <para>The order ID.</para>
        /// <remarks>
        /// <para>You can obtain this ID by calling <a href="https://help.aliyun.com/document_detail/455804.html">ListUserCertificateOrder</a>.</para>
        /// </remarks>
        /// <para>OrderId is the certificate application order ID, not CertificateId. Only orders in the CHECKING state can be withdrawn. To obtain a withdrawable order, you must first create a certificate application by calling CreateCertificateForPackageRequest, which requires a purchased certificate resource plan.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123451222</para>
        /// </summary>
        [NameInMap("OrderId")]
        [Validation(Required=false)]
        public long? OrderId { get; set; }

    }

}
