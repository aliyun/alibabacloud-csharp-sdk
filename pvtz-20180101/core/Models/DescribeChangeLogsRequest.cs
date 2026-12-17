// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pvtz20180101.Models
{
    public class DescribeChangeLogsRequest : TeaModel {
        /// <summary>
        /// <para>The end time (UNIX timestamp).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2516779348000</para>
        /// </summary>
        [NameInMap("EndTimestamp")]
        [Validation(Required=false)]
        public long? EndTimestamp { get; set; }

        /// <summary>
        /// <para>The log type to retrieve. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>PV_ZONE</b>: Operation logs for built-in authoritative zones.</description></item>
        /// <item><description><b>PV_RECORD</b>: Operation logs for DNS records.</description></item>
        /// <item><description><b>RESOLVER_RULE</b>: Operation logs for forwarding rules.</description></item>
        /// <item><description><b>CUSTOM_LINE</b>: Operation logs for custom lines.</description></item>
        /// <item><description><b>RESOLVER_ENDPOINT</b>: Operation logs for outbound endpoints.</description></item>
        /// <item><description><b>INBOUND_ENDPOINT</b>: Operation logs for inbound endpoints.</description></item>
        /// <item><description><b>CACHE_RESERVE_DOMAIN</b>: Operation logs for cache-reserved domain names.</description></item>
        /// </list>
        /// <remarks>
        /// <para>Other values are ignored, and logs of all types are retrieved.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>PV_ZONE</para>
        /// </summary>
        [NameInMap("EntityType")]
        [Validation(Required=false)]
        public string EntityType { get; set; }

        /// <summary>
        /// <para>The keyword, such as an action or content. Fuzzy match is supported and is case-insensitive.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Keyword")]
        [Validation(Required=false)]
        public string Keyword { get; set; }

        /// <summary>
        /// <para>The language of the response. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>zh: Chinese.</para>
        /// </description></item>
        /// <item><description><para>en: English.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: en.</para>
        /// 
        /// <b>Example:</b>
        /// <para>en</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The page number for a paged query. The starting value is 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page for a paged query. Maximum value: 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The start time (UNIX timestamp).</para>
        /// 
        /// <b>Example:</b>
        /// <para>1516779348000</para>
        /// </summary>
        [NameInMap("StartTimestamp")]
        [Validation(Required=false)]
        public long? StartTimestamp { get; set; }

        /// <summary>
        /// <para>The IP address of the user.</para>
        /// 
        /// <b>Example:</b>
        /// <para>192.0.XX.XX</para>
        /// </summary>
        [NameInMap("UserClientIp")]
        [Validation(Required=false)]
        public string UserClientIp { get; set; }

        /// <summary>
        /// <para>The zone ID. </para>
        /// <list type="bullet">
        /// <item><description>If ZoneId is not empty, the change logs of DNS records for the specified zone are retrieved.<br></description></item>
        /// <item><description>If ZoneId is empty, the operation logs for all zones and the change logs of DNS records for all zones under the current account are retrieved.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>df2d03865266bd9842306db586d3****</para>
        /// </summary>
        [NameInMap("ZoneId")]
        [Validation(Required=false)]
        public string ZoneId { get; set; }

    }

}
