// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cas20200407.Models
{
    public class UpdateUploadInstanceTrusteeResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the certificate.</para>
        /// 
        /// <b>Example:</b>
        /// <para>121345</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>The ID of the external subordinate CA instance to be enabled.</para>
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
        /// <para>cert_name</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5890029B-938A-589E-98B9-3DEC7BA7C400</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The operation performed on the CA certificate. The value is fixed as <b>REVOKE</b>, which indicates that the CA certificate is revoked and its status is changed to <b>REVOKE</b>.</para>
        /// <remarks>
        /// <para>This operation is supported only when the current status of the CA certificate is <b>ISSUE</b>. You can call the <a href="https://help.aliyun.com/document_detail/465954.html">DescribeCACertificate</a> operation to query the current status of the CA certificate.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>ISSUE</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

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
