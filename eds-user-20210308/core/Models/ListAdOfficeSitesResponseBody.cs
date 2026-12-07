// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eds_user20210308.Models
{
    public class ListAdOfficeSitesResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of AD workspaces for the tenant.</para>
        /// </summary>
        [NameInMap("AdOfficeSites")]
        [Validation(Required=false)]
        public List<ListAdOfficeSitesResponseBodyAdOfficeSites> AdOfficeSites { get; set; }
        public class ListAdOfficeSitesResponseBodyAdOfficeSites : TeaModel {
            /// <summary>
            /// <para>The enterprise AD domain name associated with the workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ad.example.com</para>
            /// </summary>
            [NameInMap("AdDomain")]
            [Validation(Required=false)]
            public string AdDomain { get; set; }

            /// <summary>
            /// <para>The name of the AD workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>R&amp;D department workspace</para>
            /// </summary>
            [NameInMap("AdName")]
            [Validation(Required=false)]
            public string AdName { get; set; }

            /// <summary>
            /// <para>The region ID of the AD workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("AdRegionId")]
            [Validation(Required=false)]
            public string AdRegionId { get; set; }

            /// <summary>
            /// <para>Indicates whether the AD workspace supports advanced features.</para>
            /// </summary>
            [NameInMap("IsSupportAdvancedFeatures")]
            [Validation(Required=false)]
            public bool? IsSupportAdvancedFeatures { get; set; }

            /// <summary>
            /// <para>The ID of the AD workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou+dir-363353****</para>
            /// </summary>
            [NameInMap("WorkspaceName")]
            [Validation(Required=false)]
            public string WorkspaceName { get; set; }

        }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>1CBAFFAB-B697-4049-A9B1-67E1FC5F****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
