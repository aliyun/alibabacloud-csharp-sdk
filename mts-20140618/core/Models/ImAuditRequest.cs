// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class ImAuditRequest : TeaModel {
        /// <summary>
        /// <para>The business type. Default value: public configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>139440480445****</para>
        /// </summary>
        [NameInMap("BizType")]
        [Validation(Required=false)]
        public string BizType { get; set; }

        /// <summary>
        /// <para>The JSON array of text content. This is a user-defined array. By default, a maximum of five text segments are processed. Each text segment can contain up to 10,000 characters, including punctuation marks. Specify at least one of the Images and Contents parameters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;Hello&quot;,&quot;Who are you&quot;,&quot;Where am I&quot;]</para>
        /// </summary>
        [NameInMap("Contents")]
        [Validation(Required=false)]
        public string Contents { get; set; }

        /// <summary>
        /// <para>The JSON array of image URLs. By default, a maximum of five images are processed. You can obtain the URLs by choosing <b>MPS console</b> &gt; <b>media management</b> &gt; <b>media list</b>. Specify at least one of the Images and Contents parameters. The image files to be moderated must meet the following limits. Otherwise, the job may fail:</para>
        /// <list type="bullet">
        /// <item><description><para>The size of an image does not exceed 20 MB, the height or width does not exceed 30,000 pixels, and the total number of pixels does not exceed 250 million.</para>
        /// </description></item>
        /// <item><description><para>(Recommended) The resolution of an image is no less than 256 × 256 pixels. A low resolution may affect the moderation results.</para>
        /// </description></item>
        /// </list>
        /// </summary>
        [NameInMap("Images")]
        [Validation(Required=false)]
        public string Images { get; set; }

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
        /// <para>The moderation scenarios. You can specify multiple scenarios and separate them with commas (,). For example, {&quot;porn&quot;,&quot;terrorism&quot;} indicates that the images are moderated for both pornographic content and terrorist and political content. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>porn: intelligent detection of pornographic content in images.</para>
        /// </description></item>
        /// <item><description><para>terrorism: detection of terrorist and political content in images.</para>
        /// </description></item>
        /// <item><description><para>ad: detection of ad violations in images and text.</para>
        /// </description></item>
        /// <item><description><para>qrcode: detection of QR codes in images.</para>
        /// </description></item>
        /// <item><description><para>live: detection of undesirable scenes in images.</para>
        /// </description></item>
        /// <item><description><para>logo: detection of logos in images.</para>
        /// </description></item>
        /// <item><description><para>antispam: text anti-spam. This value applies only to text.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;porn&quot;,&quot;terrorism&quot;,&quot;ad&quot;]</para>
        /// </summary>
        [NameInMap("Scenes")]
        [Validation(Required=false)]
        public string Scenes { get; set; }

    }

}
