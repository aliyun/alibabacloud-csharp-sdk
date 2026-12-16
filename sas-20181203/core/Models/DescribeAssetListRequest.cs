// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeAssetListRequest : TeaModel {
        /// <summary>
        /// <para>The page number of the current page. Pages start from 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The advanced filter conditions. The value is a JSON string. Supported keys: <b>assetType</b> (the machine_type encoding of the asset type, multiple values separated by commas), <b>tag</b> (the tag ID, multiple values separated by commas), <b>safeStatus</b> (healthCheck for baseline risks, vul for vulnerabilities, or suspicious for alerts, used to filter risky assets), <b>region</b> (the region, multiple values separated by commas), <b>clientStatus</b> (online, offline, or pause, multiple values separated by commas), <b>groupId</b> (the group ID, multiple values separated by commas), <b>os</b> (linux or windows, multiple values separated by commas), <b>remark</b> (fuzzy match for public or private IP addresses or instance names), <b>status</b> (the running status of the instance, such as Running), and <b>importentAssetName</b> (the enumeration constant name for importance: IMPORTANTASSETCODE, GENERALASSETCODE, or TESTASSETCODE).</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;assetType&quot;:&quot;0&quot;,&quot;clientStatus&quot;:&quot;online&quot;}</para>
        /// </summary>
        [NameInMap("FilterConditions")]
        [Validation(Required=false)]
        public string FilterConditions { get; set; }

        /// <summary>
        /// <para>The language of the request and response. Default value: <b>zh</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese</description></item>
        /// <item><description><b>en</b>: English</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The number of entries to return on each page. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The source IP address of the request. You do not need to specify this parameter. The system automatically obtains the value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.2.XXX.XXX</para>
        /// </summary>
        [NameInMap("SourceIp")]
        [Validation(Required=false)]
        public string SourceIp { get; set; }

    }

}
