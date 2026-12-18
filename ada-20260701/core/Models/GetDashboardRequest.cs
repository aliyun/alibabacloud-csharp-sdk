// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class GetDashboardRequest : TeaModel {
        /// <summary>
        /// <para>The unique identifier of the dashboard to be queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dash_0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("DashboardId")]
        [Validation(Required=false)]
        public string DashboardId { get; set; }

        /// <summary>
        /// <para>The version number of the dashboard.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("DashboardVersion")]
        [Validation(Required=false)]
        public string DashboardVersion { get; set; }

        /// <summary>
        /// <para>Specifies whether to return the version content.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IncludeContent")]
        [Validation(Required=false)]
        public bool? IncludeContent { get; set; }

        /// <summary>
        /// <para>The URL name of the dashboard.</para>
        /// 
        /// <b>Example:</b>
        /// <para>revenue-dashboard</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

    }

}
