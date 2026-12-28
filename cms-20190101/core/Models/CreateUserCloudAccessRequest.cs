// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class CreateUserCloudAccessRequest : TeaModel {
        /// <summary>
        /// <para>The description of the third-party cloud access record. The description must not contain an AccessKey ID or AccessKey Secret.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AWS business monitoring access</para>
        /// </summary>
        [NameInMap("CloudAccessDesc")]
        [Validation(Required=false)]
        public string CloudAccessDesc { get; set; }

        /// <summary>
        /// <para>The AccessKey ID issued by the third-party cloud, paired with CloudAccessSecret.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AKIAIOSFODNN****MPLE</para>
        /// </summary>
        [NameInMap("CloudAccessKey")]
        [Validation(Required=false)]
        public string CloudAccessKey { get; set; }

        /// <summary>
        /// <para>The AccessKey Secret of the third-party cloud, paired with CloudAccessKey.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>wJalrXUtnFEMI/K7MD****bPxRfiCYEXAMPLEKEY</para>
        /// </summary>
        [NameInMap("CloudAccessSecret")]
        [Validation(Required=false)]
        public string CloudAccessSecret { get; set; }

        /// <summary>
        /// <para>The identifier of the third-party cloud vendor. <c>aws</c> indicates Amazon Web Services.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>aws</para>
        /// </summary>
        [NameInMap("CloudType")]
        [Validation(Required=false)]
        public string CloudType { get; set; }

        /// <summary>
        /// <para>The identifier of the third-party cloud user, used to distinguish different access identities.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("CloudUserId")]
        [Validation(Required=false)]
        public string CloudUserId { get; set; }

        /// <summary>
        /// <para>The region ID of the Alibaba Cloud KMS master key. The CloudMonitor monitoring service invokes KMS in this region to generate a data key (DK).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("KmsKeyRegion")]
        [Validation(Required=false)]
        public string KmsKeyRegion { get; set; }

        /// <summary>
        /// <para>The key ID of the Alibaba Cloud KMS master key used to protect the data key (DK). The data key (DK) is used to encrypt the third-party cloud access keys.</para>
        /// 
        /// <b>Example:</b>
        /// <para>d2083c5a-4b76-4a9e-****-8a21f26fe930</para>
        /// </summary>
        [NameInMap("KmsMainKeyId")]
        [Validation(Required=false)]
        public string KmsMainKeyId { get; set; }

    }

}
