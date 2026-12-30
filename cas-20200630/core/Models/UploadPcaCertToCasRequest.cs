// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cas20200630.Models
{
    public class UploadPcaCertToCasRequest : TeaModel {
        /// <summary>
        /// <para>The primary key identity list to be synchronized to Certificate Service. Separate multiple IDs with commas (,).</para>
        /// <para>Prerequisites: The values of Ids must be obtained by calling the ListClientCertificate operation. Use the Id field (integer/int64, the primary key ID of the certificate) in the CertificateList parameter of the response.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>59425,59426</para>
        /// </summary>
        [NameInMap("Ids")]
        [Validation(Required=false)]
        public string Ids { get; set; }

    }

}
