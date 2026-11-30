// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class CreateRecognitionLibRequest : TeaModel {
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
        /// <para>The description of the recognition library. The description can be up to 128 bytes in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Used to store commodity identification samples</para>
        /// </summary>
        [NameInMap("LibDescription")]
        [Validation(Required=false)]
        public string LibDescription { get; set; }

        /// <summary>
        /// <para>The name of the recognition library. The name can be up to 64 bytes in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>landmark test suite</para>
        /// </summary>
        [NameInMap("LibName")]
        [Validation(Required=false)]
        public string LibName { get; set; }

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
