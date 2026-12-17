// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class CreateCustomEntityRequest : TeaModel {
        /// <summary>
        /// <para>The custom type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>landmark: custom landmark.</para>
        /// </description></item>
        /// <item><description><para>object: custom object.</para>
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
        /// <para>The additional information about the custom entity. The value is a JSON string and can be up to 256 bytes in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{ &quot;finegrainName&quot;:&quot;examplName&quot; }</para>
        /// </summary>
        [NameInMap("CustomEntityInfo")]
        [Validation(Required=false)]
        public string CustomEntityInfo { get; set; }

        /// <summary>
        /// <para>The name of the custom entity. The name can be up to 64 bytes in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Custom Library Entity Name</para>
        /// </summary>
        [NameInMap("CustomEntityName")]
        [Validation(Required=false)]
        public string CustomEntityName { get; set; }

        /// <summary>
        /// <para>The ID of the custom library.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CustomGroupId")]
        [Validation(Required=false)]
        public string CustomGroupId { get; set; }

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
