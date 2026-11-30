// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth20190307.Models
{
    public class Id2MetaVerifyWithOCRAdvanceRequest : TeaModel {
        /// <summary>
        /// <para>The input stream of the image for the portrait side of the ID card.
        /// Specify either CertUrl or CertFile.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("CertFile")]
        [Validation(Required=false)]
        public Stream CertFileObject { get; set; }

        /// <summary>
        /// <para>The URL of the image of the national emblem side of the ID card. You can specify either CertNationalUrl or CertNationalFile. You can also specify neither.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("CertNationalFile")]
        [Validation(Required=false)]
        public Stream CertNationalFileObject { get; set; }

        /// <summary>
        /// <para>The URL of the image for the national emblem side of the ID card.
        /// The URL must be a publicly accessible HTTP or HTTPS link.
        /// Specify either CertNationalUrl or CertNationalFile, or leave both empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://www.aliyun.com/cert.jpeg">https://www.aliyun.com/cert.jpeg</a></para>
        /// </summary>
        [NameInMap("CertNationalUrl")]
        [Validation(Required=false)]
        public string CertNationalUrl { get; set; }

        /// <summary>
        /// <para>The URL of the image for the portrait side of the ID card.
        /// The URL must be a publicly accessible HTTP or HTTPS link.
        /// Specify either CertUrl or CertFile.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://www.aliyun.com/cert.jpeg">https://www.aliyun.com/cert.jpeg</a></para>
        /// </summary>
        [NameInMap("CertUrl")]
        [Validation(Required=false)]
        public string CertUrl { get; set; }

    }

}
