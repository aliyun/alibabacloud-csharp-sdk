// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class SetGatewayADInfoRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the gateway.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gw-000eg44nmxbsfwbv****</para>
        /// </summary>
        [NameInMap("GatewayId")]
        [Validation(Required=false)]
        public string GatewayId { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the AD server. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: enables the AD server.</description></item>
        /// <item><description>false (default): purges the AD server information.</description></item>
        /// </list>
        /// <remarks>
        /// <para>Notice: </para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>If you want to enable the AD server, all parameters are required.</description></item>
        /// <item><description>If you want to disable the AD server, you only need to set IsEnabled to false.</description></item>
        /// </list>
        /// </notice>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IsEnabled")]
        [Validation(Required=false)]
        public bool? IsEnabled { get; set; }

        /// <summary>
        /// <para>The password that is used to connect to the AD server. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>If IsEnabled is set to false, you can leave this parameter empty.</description></item>
        /// <item><description>If IsEnabled is set to true, this parameter is required.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>12****</para>
        /// </summary>
        [NameInMap("Password")]
        [Validation(Required=false)]
        public string Password { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

        /// <summary>
        /// <para>The IP address of the AD server. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>If IsEnabled is set to false, you can leave this parameter empty.</description></item>
        /// <item><description>If IsEnabled is set to true, this parameter is required. You must enter a valid IP address that consists of digits and periods (.).</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>12.12.x.x</para>
        /// </summary>
        [NameInMap("ServerIp")]
        [Validation(Required=false)]
        public string ServerIp { get; set; }

        /// <summary>
        /// <para>The username that is used to connect to the AD server. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>If IsEnabled is set to false, you can leave this parameter empty.</description></item>
        /// <item><description>If IsEnabled is set to true, this parameter is required.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ale****</para>
        /// </summary>
        [NameInMap("Username")]
        [Validation(Required=false)]
        public string Username { get; set; }

    }

}
