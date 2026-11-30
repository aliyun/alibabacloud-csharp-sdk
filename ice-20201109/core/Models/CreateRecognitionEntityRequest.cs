// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class CreateRecognitionEntityRequest : TeaModel {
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
        /// <para>The additional information about the custom recognition entity. The value is a JSON string and can be up to 256 bytes in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;description&quot;: &quot;book classification&quot;}</para>
        /// </summary>
        [NameInMap("EntityInfo")]
        [Validation(Required=false)]
        public string EntityInfo { get; set; }

        /// <summary>
        /// <para>The name of the custom recognition entity. The name can be up to 64 bytes in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RecognitionEntity name</para>
        /// </summary>
        [NameInMap("EntityName")]
        [Validation(Required=false)]
        public string EntityName { get; set; }

        /// <summary>
        /// <para>The ID of the recognition library. You can call the <a href="https://help.aliyun.com/document_detail/2926699.html">ListRecognitionLibs</a> operation to obtain the ID.</para>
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
