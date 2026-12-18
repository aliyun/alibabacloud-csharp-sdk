// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class ProfileSpec : TeaModel {
        /// <summary>
        /// <para>The collection modules. Default value: cpu-stack and gpu-kernel. Module names are case-sensitive and must be unique within the same request. If gpu-kernel is not specified, CMS adds the default gpu-kernel configuration.</para>
        /// </summary>
        [NameInMap("Modules")]
        [Validation(Required=false)]
        public List<ProfileSpecModules> Modules { get; set; }
        public class ProfileSpecModules : TeaModel {
            /// <summary>
            /// <para>The name of the collection module. Valid values: gpucuda-metric, cpu-stack, and gpu-kernel. GpuKernel is an alias for gpu-kernel.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>gpu-kernel</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The parameters for the gpu-kernel module.</para>
            /// </summary>
            [NameInMap("Params")]
            [Validation(Required=false)]
            public List<ProfileSpecModulesParams> Params { get; set; }
            public class ProfileSpecModulesParams : TeaModel {
                /// <summary>
                /// <para>The name of the module parameter. Parameter names must be unique within the same module.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>backend</para>
                /// </summary>
                [NameInMap("Key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The value of the module parameter, specified as a string based on the parameter name. For backend, valid values are NonCupti and CuptiCoolBPF. Default value: NonCupti. For cudaGraphEnabled, valid values are true and false. Default value: false. If this parameter is set to true, you must specify CuptiCoolBPF for backend. For samplingFrequency, valid values are integers from 1 to 1000, and the Hz suffix is supported. Default value: 100. For samplingProbability, valid values are integers from 0 to 100. Default value: 10. This parameter is used only for the NonCupti backend.</para>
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
        /// <para>The continuous capture window, in seconds. Valid values: 5 to 300. Default value: 30.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("WindowSeconds")]
        [Validation(Required=false)]
        public int? WindowSeconds { get; set; }

    }

}
