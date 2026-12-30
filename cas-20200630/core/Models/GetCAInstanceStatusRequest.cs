// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cas20200630.Models
{
    public class GetCAInstanceStatusRequest : TeaModel {
        /// <summary>
        /// <para>The unique identifier of the client certificate or server certificate that you want to query.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/330884.html">ListClientCertificate</a> operation to query the unique identifiers of all client certificates and server certificates.</para>
        /// </remarks>
        /// <para>Note: You must specify at least one of the InstanceId and Identifier parameters. If neither parameter is specified, the API returns the 400 MissingParameter.instanceId/identifier error.</para>
        /// <para>By specifying the Identifier parameter of a client certificate or server certificate, you can query the status information of the private CA instance that issued the certificate.</para>
        /// 
        /// <b>Example:</b>
        /// <para>160ae6bb538d538c70c01f81dcf2****</para>
        /// </summary>
        [NameInMap("Identifier")]
        [Validation(Required=false)]
        public string Identifier { get; set; }

        /// <summary>
        /// <para>The ID of the private CA instance that you want to query.</para>
        /// <remarks>
        /// <para>After you purchase a private CA instance from the <a href="https://yundun.console.aliyun.com/?p=cas#/pca/rootlist">Digital Certificate Management Service console</a>, you can obtain the ID of the private CA instance by viewing the <b>details</b> of the private CA instance on the <b>Private Certificates</b> page.</para>
        /// </remarks>
        /// <para>Note: You must specify at least one of the InstanceId and Identifier parameters. If neither parameter is specified, the API returns the 400 MissingParameter.instanceId/identifier error.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cas-member-0hmi****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

    }

}
