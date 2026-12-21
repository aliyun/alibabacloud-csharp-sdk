// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyModuleConfigRequest : TeaModel {
        /// <summary>
        /// <para>The configuration item name. This is a legacy parameter of Server Guard. The current implementation does not distinguish configuration items by this parameter.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>timescan</para>
        /// </summary>
        [NameInMap("ConfigName")]
        [Validation(Required=false)]
        public string ConfigName { get; set; }

        /// <summary>
        /// <para>The module name. This is a legacy parameter of Server Guard. The current implementation does not distinguish modules by this parameter.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alihids</para>
        /// </summary>
        [NameInMap("ModuleName")]
        [Validation(Required=false)]
        public string ModuleName { get; set; }

        /// <summary>
        /// <para>The source IP address of the request. You do not need to specify this parameter. The system automatically obtains the value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.2.XXX.XXX</para>
        /// </summary>
        [NameInMap("SourceIp")]
        [Validation(Required=false)]
        public string SourceIp { get; set; }

        /// <summary>
        /// <para>The list of server UUIDs for which you want to enable the configuration. The value is a string in the JSON array format. The scheduled Webshell scan switch is enabled for the assets in the list and disabled for the remaining assets under the account. If the format is invalid, the list_102 (server list error) error code is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;a47e3713-ed22-4015-93a3-d88ebe6****&quot;]</para>
        /// </summary>
        [NameInMap("UuidList")]
        [Validation(Required=false)]
        public string UuidList { get; set; }

    }

}
