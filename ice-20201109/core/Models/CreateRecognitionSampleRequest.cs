// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class CreateRecognitionSampleRequest : TeaModel {
        /// <summary>
        /// <para>The recognition type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>landmark: custom landmark</para>
        /// </description></item>
        /// <item><description><para>object: custom object</para>
        /// </description></item>
        /// <item><description><para>logo: custom logo</para>
        /// </description></item>
        /// <item><description><para>face: custom face</para>
        /// </description></item>
        /// <item><description><para>label: custom label</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>landmark</para>
        /// </summary>
        [NameInMap("Algorithm")]
        [Validation(Required=false)]
        public string Algorithm { get; set; }

        /// <summary>
        /// <para>The ID of the entity.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>**<b><b><b><b><b><b>544cb84754</b></b></b></b></b></b></para>
        /// </summary>
        [NameInMap("EntityId")]
        [Validation(Required=false)]
        public string EntityId { get; set; }

        /// <summary>
        /// <para>The URL of the sample image.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://example.com/sample.png">https://example.com/sample.png</a></para>
        /// </summary>
        [NameInMap("ImageUrl")]
        [Validation(Required=false)]
        public string ImageUrl { get; set; }

        /// <summary>
        /// <para>The text prompt for the custom label.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Full front view</para>
        /// </summary>
        [NameInMap("LabelPrompt")]
        [Validation(Required=false)]
        public string LabelPrompt { get; set; }

        /// <summary>
        /// <para>The ID of the recognition library.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><em><b><b><b><b><b><b>24b47865c6</b></b></b></b></b></b></em>*</para>
        /// </summary>
        [NameInMap("LibId")]
        [Validation(Required=false)]
        public string LibId { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

    }

}
