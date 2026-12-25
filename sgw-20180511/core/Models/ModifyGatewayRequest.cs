// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class ModifyGatewayRequest : TeaModel {
        /// <summary>
        /// <para>The new description of the gateway. The description can be 0 to 255 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>For testing</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The ID of the gateway.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gw-0001xv7je3580031y***</para>
        /// </summary>
        [NameInMap("GatewayId")]
        [Validation(Required=false)]
        public string GatewayId { get; set; }

        /// <summary>
        /// <para>The new name of the gateway. The name must be 1 to 60 characters in length. It can contain uppercase letters, lowercase letters, Chinese characters, digits, periods (.), underscores (_), or hyphens (-). The name must start with an uppercase letter, a lowercase letter, or a Chinese character.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alex***</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

    }

}
