// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class UpdateRspDomainServerProhibitStatusForGatewayOteRequest : TeaModel {
        /// <summary>
        /// <para>The list of domain statuses to add.</para>
        /// </summary>
        [NameInMap("AddStatusList")]
        [Validation(Required=false)]
        public List<UpdateRspDomainServerProhibitStatusForGatewayOteRequestAddStatusList> AddStatusList { get; set; }
        public class UpdateRspDomainServerProhibitStatusForGatewayOteRequestAddStatusList : TeaModel {
            /// <summary>
            /// <para>The domain status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>serverDeleteProhibited</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The status description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Real-name verification failed, add the serverUpdateProhibited status</para>
            /// </summary>
            [NameInMap("StatusMsg")]
            [Validation(Required=false)]
            public string StatusMsg { get; set; }

        }

        /// <summary>
        /// <para>The idempotency parameter.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>qwoefasdf</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The list of domain statuses to delete.</para>
        /// </summary>
        [NameInMap("DeleteStatusList")]
        [Validation(Required=false)]
        public List<UpdateRspDomainServerProhibitStatusForGatewayOteRequestDeleteStatusList> DeleteStatusList { get; set; }
        public class UpdateRspDomainServerProhibitStatusForGatewayOteRequestDeleteStatusList : TeaModel {
            /// <summary>
            /// <para>The domain status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>serverDeleteProhibited</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The status description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Real-name verification passed, delete the serverUpdateProhibited status</para>
            /// </summary>
            [NameInMap("StatusMsg")]
            [Validation(Required=false)]
            public string StatusMsg { get; set; }

        }

        /// <summary>
        /// <para>The domain name.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example.com</para>
        /// </summary>
        [NameInMap("DomainName")]
        [Validation(Required=false)]
        public string DomainName { get; set; }

    }

}
