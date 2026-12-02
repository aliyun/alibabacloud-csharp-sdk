// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class WriteEntityPortraitRequest : TeaModel {
        /// <summary>
        /// <para>The inspection raw text or architecture description.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The node pool uses pay-as-you-go elastic nodes</para>
        /// </summary>
        [NameInMap("content")]
        [Validation(Required=false)]
        public string Content { get; set; }

        /// <summary>
        /// <para>The cognitive dimension identifier. Valid values: user_input, infrastructure, compute, workload, delivery, dependency, security, resilience, and observability.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>infrastructure</para>
        /// </summary>
        [NameInMap("dimension")]
        [Validation(Required=false)]
        public string Dimension { get; set; }

        /// <summary>
        /// <para>The stable name of the architecture document within the dimension. This parameter is required for arch and a 422 error is returned if it is missing. This parameter is ignored when inspection is passed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-plan</para>
        /// </summary>
        [NameInMap("docSlug")]
        [Validation(Required=false)]
        public string DocSlug { get; set; }

        /// <summary>
        /// <para>The material type. inspection indicates inspection raw text, and arch indicates architecture documents.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>inspection</para>
        /// </summary>
        [NameInMap("kind")]
        [Validation(Required=false)]
        public string Kind { get; set; }

        /// <summary>
        /// <para>The time when the inspection occurred, in UTC. This parameter is used only for inspection. If you do not specify this parameter, the current server time is used. This parameter is ignored when arch is passed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-01T06:00:00Z</para>
        /// </summary>
        [NameInMap("occurredAt")]
        [Validation(Required=false)]
        public string OccurredAt { get; set; }

        /// <summary>
        /// <para>The source of the architecture document, such as gitops, wiki, or manual. This parameter is used only for arch. Default value: manual. This parameter is ignored when inspection is passed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>manual</para>
        /// </summary>
        [NameInMap("source")]
        [Validation(Required=false)]
        public string Source { get; set; }

        /// <summary>
        /// <para>Reserved for compatibility. Architecture fact extraction is always completed before this call returns, and summary refresh starts immediately. This field no longer delays these two steps. Default value: false. When a 200 status code is returned, the summary is usually not yet complete.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("syncIngest")]
        [Validation(Required=false)]
        public bool? SyncIngest { get; set; }

        /// <summary>
        /// <para>The title of the architecture document. This parameter is used only for arch and is ignored when inspection is passed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Production cluster VPC planning</para>
        /// </summary>
        [NameInMap("title")]
        [Validation(Required=false)]
        public string Title { get; set; }

    }

}
