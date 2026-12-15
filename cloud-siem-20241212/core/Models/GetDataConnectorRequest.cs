// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloud_siem20241212.Models
{
    public class GetDataConnectorRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the data connector.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dc-d77aa32c703070bf707157bccbc115f1</para>
        /// </summary>
        [NameInMap("DataConnectorId")]
        [Validation(Required=false)]
        public string DataConnectorId { get; set; }

        /// <summary>
        /// <para>The name of the data connector.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SAS-CTDR-2026070210****</para>
        /// </summary>
        [NameInMap("DataConnectorName")]
        [Validation(Required=false)]
        public string DataConnectorName { get; set; }

        /// <summary>
        /// <para>The language of the returned message. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b> (default): Chinese.</description></item>
        /// <item><description><b>en</b>: English.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>en</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The region where the data management center for threat analysis is located. Select the region of the management center based on the region where your assets are located. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>cn-hangzhou: Select this value if your assets are located in the Chinese mainland or Hong Kong (China).</description></item>
        /// <item><description>ap-southeast-1: Select this value if your assets are located outside China.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The ID of the user whose perspective the administrator switches to.</para>
        /// 
        /// <b>Example:</b>
        /// <para>113091674488****</para>
        /// </summary>
        [NameInMap("RoleFor")]
        [Validation(Required=false)]
        public long? RoleFor { get; set; }

    }

}
