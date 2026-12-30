// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cas20200630.Models
{
    public class AssignCertificateCountRequest : TeaModel {
        /// <summary>
        /// <para>The identifier of the CA certificate. Only end-entity (SUB_ROOT) CA instances are accepted. You can call the ListPcaCaCertificate operation to obtain a list of valid CAs that contain IssuerIdentifier. Required: You must specify at least one of Id and CaIdentifier. If neither is specified, the API returns MissingParameter.Id/CaIdentifier (400).</para>
        /// 
        /// <b>Example:</b>
        /// <para>1f0167b4-ee84-XXX-49bc4d39fa68</para>
        /// </summary>
        [NameInMap("CaIdentifier")]
        [Validation(Required=false)]
        public string CaIdentifier { get; set; }

        /// <summary>
        /// <para>The total number of certificate records. If this parameter is not specified, the API returns MissingParameter.CertTotalCount (400).</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("CertTotalCount")]
        [Validation(Required=false)]
        public int? CertTotalCount { get; set; }

        /// <summary>
        /// <para>The ID of the data source to which the certificate belongs. Required: You must specify at least one of Id and CaIdentifier. If neither is specified, the API returns MissingParameter.Id/CaIdentifier (400).</para>
        /// 
        /// <b>Example:</b>
        /// <para>33285</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

    }

}
