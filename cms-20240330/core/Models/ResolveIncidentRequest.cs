// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ResolveIncidentRequest : TeaModel {
        /// <summary>
        /// <para>The contact ID of the operator.</para>
        /// 
        /// <b>Example:</b>
        /// <para>user-contact-001</para>
        /// </summary>
        [NameInMap("operatorContactId")]
        [Validation(Required=false)]
        public string OperatorContactId { get; set; }

        /// <summary>
        /// <para>The name of the operator.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Zhang San</para>
        /// </summary>
        [NameInMap("operatorName")]
        [Validation(Required=false)]
        public string OperatorName { get; set; }

        /// <summary>
        /// <para>The root cause category.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CONFIGURATION_ERROR</para>
        /// </summary>
        [NameInMap("rootCauseCategory")]
        [Validation(Required=false)]
        public string RootCauseCategory { get; set; }

        /// <summary>
        /// <para>The description of the Solutions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Normal operation restored after restarting the service</para>
        /// </summary>
        [NameInMap("solution")]
        [Validation(Required=false)]
        public string Solution { get; set; }

        /// <summary>
        /// <para>The name of the workspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>workspace-test</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
