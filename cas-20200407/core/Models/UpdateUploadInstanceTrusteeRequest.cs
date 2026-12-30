// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cas20200407.Models
{
    public class UpdateUploadInstanceTrusteeRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the certificate. You must specify either CertificateId or OrderId. They cannot both be empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>18594156</para>
        /// </summary>
        [NameInMap("CertificateId")]
        [Validation(Required=false)]
        public long? CertificateId { get; set; }

        /// <summary>
        /// <para>The ID of the instance. You can obtain the instance ID by purchasing a subscription instance in the Alibaba Cloud Management Console. The format is cas_dv-cn-XXX.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cas-ivauto-hqito6</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The custom certificate name. The name can be up to 128 characters in length and can contain all types of characters, including letters, digits, and underscores.</para>
        /// <remarks>
        /// <para>Certificate names must be unique within the same account.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>cert-1</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>Specifies whether hosting is enabled. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: Yes.</description></item>
        /// <item><description>0: No.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TrusteeFlag")]
        [Validation(Required=false)]
        public int? TrusteeFlag { get; set; }

    }

}
