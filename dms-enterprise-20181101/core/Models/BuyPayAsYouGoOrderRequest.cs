// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class BuyPayAsYouGoOrderRequest : TeaModel {
        /// <summary>
        /// <para>The commodity type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>versionType</b>: control mode</description></item>
        /// <item><description><b>SensitiveDataProtection</b>: sensitive data protection</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SensitiveDataProtection</para>
        /// </summary>
        [NameInMap("CommodityType")]
        [Validation(Required=false)]
        public string CommodityType { get; set; }

        /// <summary>
        /// <para>The usage quota for the control mode or sensitive data protection.</para>
        /// <remarks>
        /// <para>One quota can be used for only one database instance.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7</para>
        /// </summary>
        [NameInMap("InsNum")]
        [Validation(Required=false)]
        public int? InsNum { get; set; }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// <remarks>
        /// <para>You can obtain the tenant ID by moving the pointer over the profile picture in the upper-right corner of the console. For more information, see <a href="https://help.aliyun.com/document_detail/181330.html">View tenant information</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>3***</para>
        /// </summary>
        [NameInMap("Tid")]
        [Validation(Required=false)]
        public long? Tid { get; set; }

        /// <summary>
        /// <para>The type of the control mode. This parameter is required when the commodity type is set to control mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>stand</b>: stable change</description></item>
        /// <item><description><b>safety</b>: security collaboration</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>stand</para>
        /// </summary>
        [NameInMap("VersionType")]
        [Validation(Required=false)]
        public string VersionType { get; set; }

    }

}
