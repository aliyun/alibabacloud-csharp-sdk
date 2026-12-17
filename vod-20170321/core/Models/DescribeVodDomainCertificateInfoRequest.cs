// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Vod20170321.Models
{
    public class DescribeVodDomainCertificateInfoRequest : TeaModel {
        /// <summary>
        /// <para>The accelerated domain name for ApsaraVideo VOD.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example.com</para>
        /// </summary>
        [NameInMap("DomainName")]
        [Validation(Required=false)]
        public string DomainName { get; set; }

        /// <summary>
        /// <para>The internal version control parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>15682584300</para>
        /// </summary>
        [NameInMap("HeraApiAutoVersion")]
        [Validation(Required=false)]
        public string HeraApiAutoVersion { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

    }

}
