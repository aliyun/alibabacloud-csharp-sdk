// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dypnsapi20170525.Models
{
    public class GetAuthTokenRequest : TeaModel {
        /// <summary>
        /// <para>The business type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: Local phone number verification.</description></item>
        /// <item><description>1: One-click logon.<remarks>
        /// <para>Due to business process optimization, the number of calls to the client authentication API operation is reduced. This parameter is <b>required</b>.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("BizType")]
        [Validation(Required=false)]
        public int? BizType { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("CmApiCode")]
        [Validation(Required=false)]
        public int? CmApiCode { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>8</para>
        /// </summary>
        [NameInMap("CtApiCode")]
        [Validation(Required=false)]
        public int? CtApiCode { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("CuApiCode")]
        [Validation(Required=false)]
        public int? CuApiCode { get; set; }

        /// <summary>
        /// <para>The origin URL of the request. Specify the origin URL that you entered when creating the authentication scheme in the console. The format is <b>protocol + // + domain name</b>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://www.aliyundoc.com">https://www.aliyundoc.com</a></para>
        /// </summary>
        [NameInMap("Origin")]
        [Validation(Required=false)]
        public string Origin { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The scheme code.</para>
        /// <remarks>
        /// <para>Due to scheme upgrades, this parameter is <b>required</b>. Create an authentication scheme in the console and specify the scheme code. For more information, see <a href="https://help.aliyun.com/document_detail/615129.html">Manage authentication schemes</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>FC10000010643****</para>
        /// </summary>
        [NameInMap("SceneCode")]
        [Validation(Required=false)]
        public string SceneCode { get; set; }

        /// <summary>
        /// <para>The URL of the requested page. Specify the page URL that you entered when creating the authentication scheme in the console. The format is <b>protocol + // + domain name + /</b>.</para>
        /// <remarks>
        /// <para>For testing purposes, you can temporarily specify a public IP address. Use a domain name when the service goes live.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://www.aliyundoc.com/">https://www.aliyundoc.com/</a></para>
        /// </summary>
        [NameInMap("Url")]
        [Validation(Required=false)]
        public string Url { get; set; }

        [NameInMap("Version")]
        [Validation(Required=false)]
        public string Version { get; set; }

    }

}
