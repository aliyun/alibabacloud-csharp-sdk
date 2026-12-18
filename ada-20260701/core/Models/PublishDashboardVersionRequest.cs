// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class PublishDashboardVersionRequest : TeaModel {
        /// <summary>
        /// <para>The unique identifier of the target dashboard.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dash_0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("DashboardId")]
        [Validation(Required=false)]
        public string DashboardId { get; set; }

        /// <summary>
        /// <para>The version number of the dashboard to publish externally. This value is a string representing a positive integer.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("DashboardVersion")]
        [Validation(Required=false)]
        public string DashboardVersion { get; set; }

        /// <summary>
        /// <para>Pass the current Revision of the dashboard as-is for optimistic lock validation. Returns 409 Conflict.ResourceVersion if the value does not match.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dash_0123456789abcdef0123456789abcdef.2</para>
        /// </summary>
        [NameInMap("ExpectedRevision")]
        [Validation(Required=false)]
        public string ExpectedRevision { get; set; }

    }

}
