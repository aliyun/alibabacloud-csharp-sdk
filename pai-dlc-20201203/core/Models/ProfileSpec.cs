// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class ProfileSpec : TeaModel {
        /// <summary>
        /// <para>采集模块。省略时使用 cpu-stack 和 gpu-kernel。模块名称区分大小写，同一请求中不能重复。未指定 gpu-kernel 时，CMS 补齐默认的 gpu-kernel 配置。</para>
        /// </summary>
        [NameInMap("Modules")]
        [Validation(Required=false)]
        public List<ProfileSpecModules> Modules { get; set; }
        public class ProfileSpecModules : TeaModel {
            /// <summary>
            /// <para>支持 gpucuda-metric、cpu-stack 和 gpu-kernel。GpuKernel 是 gpu-kernel 的别名。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>gpu-kernel</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>gpu-kernel 支持配置模块参数。</para>
            /// </summary>
            [NameInMap("Params")]
            [Validation(Required=false)]
            public List<ProfileSpecModulesParams> Params { get; set; }
            public class ProfileSpecModulesParams : TeaModel {
                /// <summary>
                /// <para>模块参数名称。同一模块内名称不能重复。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>backend</para>
                /// </summary>
                [NameInMap("Key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>按参数名传字符串。backend 支持 NonCupti 和 CuptiCoolBPF，默认 NonCupti。cudaGraphEnabled 支持 true 和 false，默认 false，为 true 时须指定 CuptiCoolBPF。samplingFrequency 支持 1–1000 Hz 的整数，可带 Hz 后缀，默认 100。samplingProbability 支持 0–100 的整数，默认 10，仅 NonCupti 后端使用。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>NonCupti</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

        }

        /// <summary>
        /// <para>Continuous 的采集窗口，单位为秒，范围为 5–300。省略时使用 30 秒。</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("WindowSeconds")]
        [Validation(Required=false)]
        public int? WindowSeconds { get; set; }

    }

}
