// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class CreateUserCloudAccessRequest : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>AWS 业务监控接入</para>
        /// </summary>
        [NameInMap("CloudAccessDesc")]
        [Validation(Required=false)]
        public string CloudAccessDesc { get; set; }

        /// <summary>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AKIAIOSFODNN****MPLE</para>
        /// </summary>
        [NameInMap("CloudAccessKey")]
        [Validation(Required=false)]
        public string CloudAccessKey { get; set; }

        /// <summary>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>wJalrXUtnFEMI/K7MD****bPxRfiCYEXAMPLEKEY</para>
        /// </summary>
        [NameInMap("CloudAccessSecret")]
        [Validation(Required=false)]
        public string CloudAccessSecret { get; set; }

        /// <summary>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>aws</para>
        /// </summary>
        [NameInMap("CloudType")]
        [Validation(Required=false)]
        public string CloudType { get; set; }

        /// <summary>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("CloudUserId")]
        [Validation(Required=false)]
        public string CloudUserId { get; set; }

        /// <summary>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("KmsKeyRegion")]
        [Validation(Required=false)]
        public string KmsKeyRegion { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>d2083c5a-4b76-4a9e-****-8a21f26fe930</para>
        /// </summary>
        [NameInMap("KmsMainKeyId")]
        [Validation(Required=false)]
        public string KmsMainKeyId { get; set; }

    }

}
