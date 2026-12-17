// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class CreateCustomGroupRequest : TeaModel {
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
        /// <para>The description of the custom library. The description can be up to 128 bytes in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>For landmark testing</para>
        /// </summary>
        [NameInMap("CustomGroupDescription")]
        [Validation(Required=false)]
        public string CustomGroupDescription { get; set; }

        /// <summary>
        /// <para>The name of the custom library. The name can be up to 64 bytes in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>landmark test library</para>
        /// </summary>
        [NameInMap("CustomGroupName")]
        [Validation(Required=false)]
        public string CustomGroupName { get; set; }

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
