// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Elasticsearch20170613.Models
{
    public class UpdateWhiteIpsRequest : TeaModel {
        /// <summary>
        /// <para>The IP address information in the whitelist.</para>
        /// </summary>
        [NameInMap("esIPWhitelist")]
        [Validation(Required=false)]
        public List<string> EsIPWhitelist { get; set; }

        /// <summary>
        /// <para>Updates the whitelist configuration of the instance by using a whitelist group. You can update only one whitelist group.</para>
        /// <remarks>
        /// <para>Notice:  You cannot configure esIPWhitelist and whiteIpGroup at the same time.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("whiteIpGroup")]
        [Validation(Required=false)]
        public UpdateWhiteIpsRequestWhiteIpGroup WhiteIpGroup { get; set; }
        public class UpdateWhiteIpsRequestWhiteIpGroup : TeaModel {
            /// <summary>
            /// <para>The name of the whitelist group. This parameter is required if the whiteIpGroup parameter is specified.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test_group</para>
            /// </summary>
            [NameInMap("groupName")]
            [Validation(Required=false)]
            public string GroupName { get; set; }

            /// <summary>
            /// <para>The list of IP addresses in the whitelist group.</para>
            /// </summary>
            [NameInMap("ips")]
            [Validation(Required=false)]
            public List<string> Ips { get; set; }

            /// <summary>
            /// <para>The type of the IP address whitelist. Set the value to <b>PRIVATE_ES</b>, which indicates a private network access whitelist.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PRIVATE_ES</para>
            /// </summary>
            [NameInMap("whiteIpType")]
            [Validation(Required=false)]
            public string WhiteIpType { get; set; }

        }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use the client to generate the value, but you must ensure that it is unique among different requests. The token can contain a maximum of 64 ASCII characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5A2CFF0E-5718-45B5-9D4D-70B3FF****</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The modification method. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>Cover (default): Overwrites the IP addresses in the original whitelist with the value of the ips parameter.</para>
        /// </description></item>
        /// <item><description><para>Append: Adds the IP addresses specified by the ips parameter to the original whitelist.</para>
        /// </description></item>
        /// <item><description><para>Delete: Removes the IP addresses specified by the ips parameter from the original whitelist. You must retain at least one IP address.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Cover</para>
        /// </summary>
        [NameInMap("modifyMode")]
        [Validation(Required=false)]
        public string ModifyMode { get; set; }

    }

}
