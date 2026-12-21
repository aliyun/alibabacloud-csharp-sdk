// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class RestoreDashboardVersionRequest : TeaModel {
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
        /// <para>The historical version number to restore. The value is a positive integer string.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("DashboardVersion")]
        [Validation(Required=false)]
        public string DashboardVersion { get; set; }

        /// <summary>
        /// <para>The current <c>Revision</c> of the dashboard, which is passed as-is for optimistic locking validation. If the value does not match, a <c>409 Conflict.ResourceVersion</c> error is returned.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dash_0123456789abcdef0123456789abcdef.3</para>
        /// </summary>
        [NameInMap("ExpectedRevision")]
        [Validation(Required=false)]
        public string ExpectedRevision { get; set; }

    }

}
