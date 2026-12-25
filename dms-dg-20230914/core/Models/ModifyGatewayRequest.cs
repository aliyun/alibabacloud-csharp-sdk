// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_dg20230914.Models
{
    public class ModifyGatewayRequest : TeaModel {
        /// <summary>
        /// <para>The gateway description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DG_Test</para>
        /// </summary>
        [NameInMap("GatewayDesc")]
        [Validation(Required=false)]
        public string GatewayDesc { get; set; }

        /// <summary>
        /// <para>The gateway ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dg-nmz841r7b681****</para>
        /// </summary>
        [NameInMap("GatewayId")]
        [Validation(Required=false)]
        public string GatewayId { get; set; }

        /// <summary>
        /// <para>The gateway name.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("GatewayName")]
        [Validation(Required=false)]
        public string GatewayName { get; set; }

    }

}
