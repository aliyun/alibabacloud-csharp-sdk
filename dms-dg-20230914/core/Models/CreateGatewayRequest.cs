// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_dg20230914.Models
{
    public class CreateGatewayRequest : TeaModel {
        /// <summary>
        /// <para>The description of the gateway, such as its purpose.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DG_Test</para>
        /// </summary>
        [NameInMap("GatewayDesc")]
        [Validation(Required=false)]
        public string GatewayDesc { get; set; }

        /// <summary>
        /// <para>The name of the gateway.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DG</para>
        /// </summary>
        [NameInMap("GatewayName")]
        [Validation(Required=false)]
        public string GatewayName { get; set; }

        /// <summary>
        /// <para>The region where the new gateway is located.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
