// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class GetAuditConversionSourceResponseBody : TeaModel {
        /// <summary>
        /// <para>The normalized ID of the transformation object.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cluster-A</para>
        /// </summary>
        [NameInMap("id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>Indicates whether the object is selected for the transformation list of the current type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The object is selected.</description></item>
        /// <item><description>false: The object is not selected. This value is also returned when no audit configuration exists. It does not indicate whether the object is online or the task is healthy.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("selected")]
        [Validation(Required=false)]
        public bool? Selected { get; set; }

    }

}
